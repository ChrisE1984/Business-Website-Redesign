using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.dtos
{
    public class UpdateInventoryDto
    {

        public string Name { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int Price { get; set; } 
    }
}