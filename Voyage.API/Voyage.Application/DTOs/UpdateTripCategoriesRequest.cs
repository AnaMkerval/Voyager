using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.DTOs
{
    public class UpdateTripCategoriesRequest
    {
        public List<UpdateTripCategoryRequest> categories { get; set; } = new();
    }
}
