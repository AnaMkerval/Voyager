using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Application.DTOs;
using Voyager.Domain.Enums;

namespace Voyager.Application.ServiceInterfaces
{
    public interface ITripService
    {
        Task<Guid> CreateTripAsync(Guid userId, CreateTripRequest request);
        Task<List<TripBudgetListItemDto>> GetTripsAsync(Guid userId, TripStatus? status);
        Task<TripBudgetDetailsDto> GetTripDetailsAsync(Guid userId, Guid tripId);
        Task UpdateTripCategoryBudgetsAsync(Guid userId, Guid tripId, UpdateTripCategoriesRequest request);
        Task<Guid> AddExpenseAsync(Guid userId, Guid tripId, CreateExpenseRequest request);
        Task DeleteTripAsync(Guid userId, Guid tripId);

    }
}
