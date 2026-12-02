using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class ShopInfo
    {
        public int Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Hours { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

    }
}