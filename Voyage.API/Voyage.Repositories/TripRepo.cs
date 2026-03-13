using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Entity;
using Voyager.Persistance.Context;
using Voyager.Application.Interfaces;
namespace Voyage.Repositories
{
    public class TripRepo: ITripRepo
    {
        private readonly VoyageDbContext _db;

        public TripRepo(VoyageDbContext db)
        {
            _db = db;
        }

        public Task<List<Trip>> GetTripsWithExpensesAsync(Guid userId)
        {
            return _db.Trips
         .Where(t => t.UserId == userId)
         .Include(t => t.Expenses)
         .Include(t => t.Categories)   
         .AsNoTracking()
         .ToListAsync();
        }

        public Task<Trip?> GetTripWithDetailsAsync(Guid userId, Guid tripId)
        {
            return _db.Trips
                .Where(t => t.UserId == userId && t.Id == tripId)
                .Include(t => t.Categories)
                .Include(t => t.Expenses)
                .FirstOrDefaultAsync();
        }

    }
}
