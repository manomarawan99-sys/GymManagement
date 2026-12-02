using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM01.Entities
{
    public class Address
    {
        public string Street { get; set; } = default!;
        public string Country { get; set; } = default!;
        public int BuildingNumber { get; set; }

    }
}
