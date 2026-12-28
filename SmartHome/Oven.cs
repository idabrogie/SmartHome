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
        public void StartHeating()
        {
            Console.WriteLine("Oven: start heating");
        }

        public void StopHeating()
        {
            Console.WriteLine("Oven: stop heating");
        }

        public void PrintHeatingEnergy()
        {
            double enegryLevel = 2.5;
            Console.WriteLine($"{Brand} oven uses {enegryLevel} kWh per day.");
        }
    }
}
