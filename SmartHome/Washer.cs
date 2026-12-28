using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    internal class Washer
    {
        public string Brand { get; }
        public int CapacityKg { get; }

        public Washer(string brand, int capacityKg)
        {
            Brand = brand;
            CapacityKg = capacityKg;  
        }
    }
}
