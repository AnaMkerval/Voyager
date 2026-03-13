using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Enums;

namespace Voyager.Domain.Entity
{
    public class TripPlannedCategory
    {
        public Guid Id { get; set; }

        public Guid TripId { get; set; }
        public Trip Trip { get; set; } = null!;

       public TripCategoryName Name { get; set; }
               
        public string Icon { get; set; } = "";

        
        public string ColorHex { get; set; } 

        public decimal BudgetAmount { get; set; }
    }
}
