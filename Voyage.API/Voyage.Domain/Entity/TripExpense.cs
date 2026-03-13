using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Enums;

namespace Voyager.Domain.Entity
{
    public class TripExpense
    {
        public Guid Id { get; set; }

        public Guid TripId { get; set; }
        public Trip Trip { get; set; } = null!;
               
        public TripCategoryName CategoryName { get; set; }

        public decimal Amount { get; set; }
        public DateTime DateUtc { get; set; }

        public string Note { get; set; } = "";

       
    }
}
