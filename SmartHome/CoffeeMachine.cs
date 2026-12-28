using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class CoffeeMachine
    {
        public string Brand { get; }
        public int CupsPerBrew { get; }

        public CoffeeMachine(string brand, int cupsPerBrew)
        {
            Brand = brand;
            CupsPerBrew = cupsPerBrew;
        }

        public void StartBrewing()
        {
            Console.WriteLine("Coffe machine: Start brewing");
        }

        public void StopBrewing()
        {
            Console.WriteLine("Coffe machine: Stop brewing");
        }

        public void PrintBrewingEnergy()
        {
            double enegryLevel = 0.4;
            Console.WriteLine($"{Brand} Coffe machine uses {enegryLevel} kWh per day.");
        }
    }
    }
}
