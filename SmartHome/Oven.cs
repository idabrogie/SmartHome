using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Oven : Appliance
    {
        public int MaxTemperature { get; }

        public Oven(string brand, int maxTemperature) : base(brand, "Kitchen")
        {
            MaxTemperature = maxTemperature;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine("Oven: start heating");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine("Oven: stop heating");
        }
        public override double GetDailyEnergyUsage() => 2.5;
        public void PrintHeatingEnergy()
        {
            double enegryLevel = 2.5;
            Console.WriteLine($"{Brand} oven uses {enegryLevel} kWh per day.");
        }
    }
}
