using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    internal class Refrigerator
    {
        public string Brand { get; }
        public int Temperature { get; }

        public Refrigerator(string brand, int temperature)
        {
            Brand = brand;
            Temperature = temperature;
        }
    }
}
