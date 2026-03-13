using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Domain.Enums
{
    public static class TripCategoryAdditionalInfo
    {
        public static string GetColor(TripCategoryName name)
        {
            return name switch
            {
                TripCategoryName.Transportation => "#3B82F6",  // blue
                TripCategoryName.Food => "#F97316",            // orange
                TripCategoryName.Accommodation => "#10B981",   // green
                TripCategoryName.BankingInsurance => "#6366F1",
                TripCategoryName.Misc => "#6B7280",
                TripCategoryName.Entertainment => "#EC4899",
                TripCategoryName.Beauty => "#D946EF",
                TripCategoryName.Shopping => "#F43F5E",
                TripCategoryName.Sightseeing => "#14B8A6",
                TripCategoryName.BusinessDinners => "#8B5CF6",
                _ => "#6B7280"
            };
        }

        public static string GetIcon(TripCategoryName name)
        {
            return name switch
            {
                TripCategoryName.Transportation => "car",
                TripCategoryName.Food => "fork.knife",
                TripCategoryName.Accommodation => "bed.double",
                TripCategoryName.BankingInsurance => "creditcard",
                TripCategoryName.Misc => "ellipsis.circle",
                TripCategoryName.Entertainment => "gamecontroller",
                TripCategoryName.Beauty => "sparkles",
                TripCategoryName.Shopping => "bag",
                TripCategoryName.Sightseeing => "camera",
                TripCategoryName.BusinessDinners => "person.2"
              
            };
        }
    }

}
