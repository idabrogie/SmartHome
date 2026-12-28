using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    internal class RobotVaccum
    {
        public string Brand { get; }
        public int BatteryLevel { get; }

        public RobotVaccum(string brand, int batteryLevel)
        {
            Brand = brand;
            BatteryLevel = batteryLevel;
        }

        public void StartCleaning()
        {
            Console.WriteLine("Robot Vaccum: Start cleaning");
        }

        public void StopCleaning()
        {
            Console.WriteLine("Robot Vaccum: Stop cleaning");
        }

        public void PrintCleaningEnergy()
        {
            double enegryLevel = 0.4;
            Console.WriteLine($"{Brand} robot vaccum uses {enegryLevel} kWh per day.");
        }
    }
}
