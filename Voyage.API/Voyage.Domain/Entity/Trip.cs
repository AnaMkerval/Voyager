using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Domain.Entity
{
    public class Trip
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        
        public string Destination { get; set; } = "";

        
        public string Flag { get; set; } = "";

        public DateTime StartDateUtc { get; set; }
        public DateTime EndDateUtc { get; set; }

       
        public decimal Budget { get; set; }

        

        public List<TripPlannedCategory> Categories { get; set; } = new();
        public List<TripExpense> Expenses { get; set; } = new();
    }
}
