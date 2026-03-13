using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Entity;

namespace Voyager.Application.Interfaces
{
    public interface ITripRepo
    {
        Task<Trip?> GetTripWithDetailsAsync(Guid userId, Guid tripId);
        Task<List<Trip>> GetTripsWithExpensesAsync(Guid userId);
    }
}
