using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Refrigerator : Appliance
    {
        public int Temperature { get; }

        public Refrigerator(string brand, int temperature) : base(brand, "Kitchen")
        {
            Temperature = temperature;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine("Refrigerator: Start cooling");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine("Refrigerator: Stop cooling");
        }

        public override double GetDailyEnergyUsage() => 3.6;

        public void PrintCoolingEnergy()
        {
            double enegryLevel = 3.6;
            Console.WriteLine($"{Brand} refrigerator uses {enegryLevel} kWh per day");
        }
    }
}
