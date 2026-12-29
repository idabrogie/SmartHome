namespace SmartHome
{
    public class RobotVaccum : Appliance
    {
        public int BatteryLevel { get; }

        public RobotVaccum(string brand, int batteryLevel) : base(brand, "Hallway")
        {
            BatteryLevel = batteryLevel;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine("Robot Vaccum: Start cleaning");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine("Robot Vaccum: Stop cleaning");
        }

        public override double GetDailyEnergyUsage() => 0.4;

        public void PrintCleaningEnergy()
        {
            double enegryLevel = 0.4;
            Console.WriteLine($"{Brand} robot vaccum uses {enegryLevel} kWh per day.");
        }
    }
}
