using System;
using System.Collections.Generic;

namespace SmartHome;
public class Program
{
    static void Main()
    {
        List<Appliance> devices = new List<Appliance>();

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
    static void RunMorningRoutine(List<Appliance> devices)
    {
        foreach (Appliance device in devices)
        {
            device.TurnOn();
            device.TurnOff();
        }
    }
    static void ReportAllEnergy(List<Appliance> devices)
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