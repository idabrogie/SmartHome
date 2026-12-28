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

        public void StopWash()
        {
            Console.WriteLine("Robot Vaccum: Stop cleaning");
        }

        public void PrintWashEnergy()
        {
            double enegryLevel = 0;
            Console.WriteLine($"Robot Vaccum enegry level: {enegryLevel}");
        }
    }
}
