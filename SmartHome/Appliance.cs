using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome
{
    public class Appliance
    {
        public string Brand { get; }
        public string Room { get; }
        public bool IsOn { get; protected set; }

        public Appliance(string brand, string room)
        {
            Brand = brand;
            Room = room;
            IsOn = false;
        }

        public virtual string GetInfo()
        {
            return $"{Brand} in {Room}";
        }

        public virtual void TurnOn()
        {
            IsOn = true;
        }

        public virtual void TurnOff()
        {
            IsOn = false;
        }

        public virtual double GetDailyEnergyUsage()
        {
            return 0;
        }
    }
}
