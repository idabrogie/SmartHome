using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class CoffeeMachine : Appliance
    {
        public int CupsPerBrew { get; }

        public CoffeeMachine(string brand, int cupsPerBrew): base(brand, "Kitchen") 
        {
            CupsPerBrew = cupsPerBrew;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine("Coffe machine: Start brewing");
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CupsPerBrew} cups per brew";
        }

        public override double GetDailyEnergyUsage() => 0.3;

        public void PrintBrewingEnergy()
        {
            double enegryLevel = 0.3;
            Console.WriteLine($"{Brand} Coffe machine uses {enegryLevel} kWh per day.");
        }
    }
}
