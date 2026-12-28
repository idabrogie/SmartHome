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
    }
}
