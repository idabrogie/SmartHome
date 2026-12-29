using System;
using System.Collections.Generic;

namespace SmartHome;
public class Program
{
    static void Main()
    {
        List<object> devices = new List<object>();

        Washer washer = new Washer("LG", 8);
        devices.Add(washer);

        Refrigerator refrigator = new Refrigerator("Elektrolux", 4);
        devices.Add(refrigator);

        Oven oven = new Oven("Samsung", 250);
        devices.Add(oven);

        RobotVaccum robotVaccum = new RobotVaccum("Xiaomi", 80);
        devices.Add(robotVaccum);

        devices.Add(new CoffeeMachine("Moccamaster", 6));

        RunMorningRoutine(devices);
        Console.WriteLine();
        ReportAllEnergy(devices);
    }
    static void RunMorningRoutine(List<object> devices)
    {
        foreach (object device in devices)
        {
            if(device is Washer)
            {
                Washer washer = (Washer)device;
                washer.TurnOn();
                washer.TurnOff();
            }

            if (device is Refrigerator)
            {
                Refrigerator refrigerator = (Refrigerator)device;
                refrigerator.TurnOn();
                refrigerator.TurnOff();
            }

            if (device is Oven)
            {
                Oven oven = (Oven)device;
                oven.TurnOn();
                oven.TurnOff();
            }

            if(device is RobotVaccum)
            {
                RobotVaccum robotVaccum = (RobotVaccum)device;
                robotVaccum.TurnOn();
                robotVaccum.TurnOff();
            }

            if (device is CoffeeMachine coffeeMachine)
            {
                coffeeMachine.TurnOn();
                coffeeMachine.TurnOff();
            }
        }
    }
    static void ReportAllEnergy(List<object> devices)
    {
        foreach (object device in devices)
        {
            if (device is Washer washer)
            {
                washer.PrintWashEnergy();
            }

            if (device is Refrigerator)
            {
                Refrigerator refrigerator = (Refrigerator)device;
                refrigerator.PrintCoolingEnergy();
            }

            if (device is Oven)
            {
                Oven oven = (Oven)device;
                oven.PrintHeatingEnergy();
            }

            if (device is RobotVaccum)
            {
                RobotVaccum robotVaccum = (RobotVaccum)device;
                robotVaccum.PrintCleaningEnergy();
            }

            if (device is CoffeeMachine coffeeMachine)
            {
                coffeeMachine.PrintBrewingEnergy();
            }


        }
    }
}