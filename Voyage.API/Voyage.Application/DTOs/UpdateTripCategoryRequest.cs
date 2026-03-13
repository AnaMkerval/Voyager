using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.DTOs
{
    public class UpdateTripCategoryRequest
    {
        public string name { get; set; } = "";
        public double budgetAmount { get; set; }
    }
}
