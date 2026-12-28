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

        public void StartCooling()
        {
            Console.WriteLine("Refrigerator: Start cooling");
        }

        public void StopCooling()
        {
            Console.WriteLine("Refrigerator: Stop cooling");
        }

        public void PrintCoolingEnergy()
        {
            double enegryLevel = 3.6;
            Console.WriteLine($"{Brand} refrigerator uses {enegryLevel} kWh per day");
        }
    }
}
