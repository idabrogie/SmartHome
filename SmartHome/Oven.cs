using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    internal class Oven
    {
        public string Brand { get; }
        public int MaxTemperature { get; }

        public Oven(string brand, int maxTemperature)
        {
            Brand = brand;
            MaxTemperature = maxTemperature;
        }
    }
}
