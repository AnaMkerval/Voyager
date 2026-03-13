using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.DTOs
{
    public class CreateTripRequest
    {
        public Guid userId { get; set; }

        public string destination { get; set; } = "";
        public string flag { get; set; } = "";

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }

        public double budget { get; set; }

        public List<CreateTripCategoryRequest> categories { get; set; } = new();
    }
}
