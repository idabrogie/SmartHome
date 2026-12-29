using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Washer: Appliance
    {
        public int CapacityKg { get; }

        public Washer(string brand, int capacityKg): base(brand, "Laundry room")
        {
            CapacityKg = capacityKg;  
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine("Washing machine: Start washing");
        }

        public override double GetDailyEnergyUsage() => 1.2;

        public void PrintWashEnergy()
        {
            double enegryLevel = 1.2;
            Console.WriteLine($"Washing machine uses {enegryLevel} kWh per day");
        }
    }
}