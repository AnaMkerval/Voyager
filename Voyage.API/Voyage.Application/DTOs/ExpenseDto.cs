using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.DTOs
{
    public class ExpenseDto
    {
        public Guid id { get; set; }
        public string categoryName { get; set; } = "";  
        public double amount { get; set; }
        public DateTime date { get; set; }
        public string note { get; set; } = "";
    }
}
