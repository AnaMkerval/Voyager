using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.DTOs
{
    public class TripCtegoryDto
    {
        public string name { get; set; } = "";        
        public string icon { get; set; } = "";       
        public string colorHex { get; set; } = "";    

        public double budgetAmount { get; set; }      
        public double spentAmount { get; set; }    
    }
}
