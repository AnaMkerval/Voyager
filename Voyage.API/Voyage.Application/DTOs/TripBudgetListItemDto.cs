using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Enums;

namespace Voyager.Application.DTOs
{
    public class TripBudgetListItemDto
    {
        public Guid id { get; set; }

        public string destination { get; set; } = "";
        public string flag { get; set; } = "";

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }

        public double budget { get; set; }
        public double spent { get; set; }
        public BudgetStatus budgetStatus { get; set; }

        public TripStatus status { get; set; }
        public List<TripCtegoryDto> categories { get; set; } = new();
    }
}
