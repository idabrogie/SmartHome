using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Washer
    {
        public string Brand { get; }
        public int CapacityKg { get; }

        public Washer(string brand, int capacityKg)
        {
            Brand = brand;
            CapacityKg = capacityKg;  
        }

        public void TurnOn()
        {
            Console.WriteLine("Washing machine: Start washing");
        }

        public void TurnOff()
        {
            Console.WriteLine("Washing machine: Stop washing");
        }

        public void PrintWashEnergy()
        {
            double enegryLevel = 1.2;
            Console.WriteLine($"Washing machine uses {enegryLevel} kWh per day");
        }
    }
}