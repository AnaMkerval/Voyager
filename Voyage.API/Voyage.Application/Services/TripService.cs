using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Voyager.Application.DTOs;
using Voyager.Application.Errors;
using Voyager.Application.Interfaces;
using Voyager.Application.ServiceInterfaces;
using Voyager.Domain.Entity;
using Voyager.Domain.Enums;

namespace Voyager.Application.Services
{
    public class TripService:ITripService
    {
        private readonly IUserService _userService;
        private readonly IBaseRepo<Trip> _tripRepo;
        private readonly IBaseRepo<TripExpense> _expenseRepo;
        private readonly ITripRepo _tripReadRepo;

        public TripService(
            IUserService userService,
            IBaseRepo<Trip> tripRepo,
            IBaseRepo<TripExpense> expenseRepo,
            ITripRepo tripReadRepo)
        {
            _userService = userService;
            _tripRepo = tripRepo;
            _expenseRepo = expenseRepo;
            _tripReadRepo = tripReadRepo;
        }

        public async Task<Guid> CreateTripAsync(Guid userId, CreateTripRequest request)
        {
            await _userService.GetOrCreateAsync(userId);

            if (request.endDate <= request.startDate)
                throw new VoyagerExceptions("End date must be after start date.", "INVALID_DATES");

            var trip = new Trip
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Destination = request.destination.Trim(),
                Flag = request.flag.Trim(),
                StartDateUtc = EnsureUtc(request.startDate),
                EndDateUtc = EnsureUtc(request.endDate),
                Budget = (decimal)request.budget,
            };

            foreach (var c in request.categories)
            {
                var name = ParseCategoryName(c.name);
                trip.Categories.Add(new TripPlannedCategory
                {
                    Id = Guid.NewGuid(),
                    TripId = trip.Id,
                    Name = name,
                    Icon = TripCategoryAdditionalInfo.GetIcon(name),
                    ColorHex = TripCategoryAdditionalInfo.GetColor(name),
                    BudgetAmount = (decimal)c.budgetAmount
                });
            }

            await _tripRepo.AddAsync(trip);
            await _tripRepo.SaveChangesAsync();
            return trip.Id;
        }

        public async Task<List<TripBudgetListItemDto>> GetTripsAsync(Guid userId, TripStatus? status)
        {
            await _userService.GetOrCreateAsync(userId);

            var now = DateTime.UtcNow;
            var trips = await _tripReadRepo.GetTripsWithExpensesAsync(userId);

            var list = trips.Select(t =>
            {
                var spent = t.Expenses.Sum(e => e.Amount);
                var st = ComputeStatus(t.StartDateUtc, t.EndDateUtc, now);
                var budgetStatus = ComputeBudgetStatus(t.Budget, spent);

                var spentByCategory = t.Expenses
                    .GroupBy(e => e.CategoryName)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

                var categories = t.Categories
                    .OrderBy(c => (int)c.Name)
                    .Select(c =>
                    {
                        spentByCategory.TryGetValue(c.Name, out var categorySpent);

                        return new TripCtegoryDto
                        {
                            name = c.Name.ToString(),
                            icon = c.Icon,
                            colorHex = c.ColorHex,
                            budgetAmount = (double)c.BudgetAmount,
                            spentAmount = (double)categorySpent
                        };
                    })
                    .ToList();

                return new TripBudgetListItemDto
                {
                    id = t.Id,
                    destination = t.Destination,
                    flag = t.Flag,
                    startDate = t.StartDateUtc,
                    endDate = t.EndDateUtc,
                    budget = (double)t.Budget,
                    spent = (double)spent,
                    budgetStatus = budgetStatus,
                    status = st,
                    categories = categories
                };
            });

            if (status.HasValue)
                list = list.Where(x => x.status == status.Value);

            return list
                .OrderBy(x => x.status) // Future, Ongoing, Completed
                .ThenBy(x => x.startDate)
                .ToList();
        }

        public async Task<TripBudgetDetailsDto> GetTripDetailsAsync(Guid userId, Guid tripId)
        {
            await _userService.GetOrCreateAsync(userId);

            var trip = await _tripReadRepo.GetTripWithDetailsAsync(userId, tripId);
            if (trip == null)
                throw new VoyagerExceptions("Trip not found.", "TRIP_NOT_FOUND", HttpStatusCode.NotFound);

            var now = DateTime.UtcNow;
            var totalSpent = trip.Expenses.Sum(e => e.Amount);
            var status = ComputeStatus(trip.StartDateUtc, trip.EndDateUtc, now);

            var budgetStatus = ComputeBudgetStatus(trip.Budget, totalSpent);
            var spentByCategory = trip.Expenses
                .GroupBy(e => e.CategoryName)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

            var categories = trip.Categories
                .OrderBy(c => (int)c.Name)
                .Select(c =>
                {
                    spentByCategory.TryGetValue(c.Name, out var spent);
                    return new TripCtegoryDto
                    {
                        name = c.Name.ToString(),
                        icon = c.Icon,
                        colorHex = c.ColorHex,
                        budgetAmount = (double)c.BudgetAmount,

                        spentAmount = (double)spent
                    };
                })
                .ToList();

            

            return new TripBudgetDetailsDto
            {
                id = trip.Id,
                destination = trip.Destination,
                flag = trip.Flag,
                startDate = trip.StartDateUtc,
                endDate = trip.EndDateUtc,
                budget = (double)trip.Budget,
                spent = (double)totalSpent,
                status = status,
                budgetStatus = budgetStatus,
                categories = categories
            };
        }

        public async Task UpdateTripCategoryBudgetsAsync(Guid userId, Guid tripId, UpdateTripCategoriesRequest request)
        {
            await _userService.GetOrCreateAsync(userId);

            var trip = await _tripReadRepo.GetTripWithDetailsAsync(userId, tripId);
            if (trip == null)
                throw new VoyagerExceptions("Trip not found.", "TRIP_NOT_FOUND", HttpStatusCode.NotFound);

            var status = ComputeStatus(trip.StartDateUtc, trip.EndDateUtc, DateTime.UtcNow);
            if (status == TripStatus.Completed)
                throw new VoyagerExceptions("Cannot edit planned budget for completed trips.", "CANNOT_EDIT_COMPLETED", HttpStatusCode.Conflict);

            
            var requestMap = request.categories
                .ToDictionary(
                    c => ParseCategoryName(c.name),
                    c => (decimal)c.budgetAmount
                );

          
            foreach (var category in trip.Categories)
            {
                if (requestMap.TryGetValue(category.Name, out var newBudget))
                {
                    category.BudgetAmount = newBudget;
                }
            }

            trip.Budget = trip.Categories.Sum(c => c.BudgetAmount);

            await _tripRepo.SaveChangesAsync();
        }

        public async Task<Guid> AddExpenseAsync(Guid userId, Guid tripId, CreateExpenseRequest request)
        {
            await _userService.GetOrCreateAsync(userId);

            var trip = await _tripReadRepo.GetTripWithDetailsAsync(userId, tripId);
            if (trip == null)
                throw new VoyagerExceptions("Trip not found.", "TRIP_NOT_FOUND", HttpStatusCode.NotFound);

            var status = ComputeStatus(trip.StartDateUtc, trip.EndDateUtc, DateTime.UtcNow);

            if (status != TripStatus.Ongoing)
                throw new VoyagerExceptions("Expenses Can be Added to Only Ongoing.", "CANNOT_ADD_EXPENSE", HttpStatusCode.Conflict);



            var category = ParseCategoryName(request.categoryName);

            if (!trip.Categories.Any(c => c.Name == category))
                throw new VoyagerExceptions("Expense category not found in planned categories for this trip.", "CATEGORY_NOT_IN_TRIP");

            var expense = new TripExpense
            {
                Id = Guid.NewGuid(),
                TripId = trip.Id,
                CategoryName = category,
                Amount = (decimal)request.amount,
                DateUtc = EnsureUtc(request.date),
                Note = request.note ?? ""
            };

            await _expenseRepo.AddAsync(expense);
            await _expenseRepo.SaveChangesAsync();
            return expense.Id;
        }

        private static DateTime EnsureUtc(DateTime dt)
        {
            
            return dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }

        private static TripStatus ComputeStatus(DateTime startUtc, DateTime endUtc, DateTime nowUtc)
        {
            if (nowUtc < startUtc) return TripStatus.Future;
            if (nowUtc > endUtc) return TripStatus.Completed;
            return TripStatus.Ongoing;
        }

        private static TripCategoryName ParseCategoryName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                throw new VoyagerExceptions("Category name is required.", "CATEGORY_REQUIRED");

            if (Enum.TryParse<TripCategoryName>(raw.Trim(), true, out var parsed))
                return parsed;

            throw new VoyagerExceptions($"Invalid categoryName '{raw}'.", "INVALID_CATEGORY");
        }
        private static BudgetStatus ComputeBudgetStatus(decimal budget, decimal spent)
    => spent > budget ? BudgetStatus.Exceeded : BudgetStatus.OnPlan;



        public async Task DeleteTripAsync(Guid userId, Guid tripId)
        {
            await _userService.GetOrCreateAsync(userId);

            var trip = await _tripRepo.GetByIdAsync(tripId);

            if (trip == null || trip.UserId != userId)
                throw new VoyagerExceptions("Trip not found.", "TRIP_NOT_FOUND", HttpStatusCode.NotFound);

            _tripRepo.Remove(trip);

            await _tripRepo.SaveChangesAsync();
        }
    }



}
