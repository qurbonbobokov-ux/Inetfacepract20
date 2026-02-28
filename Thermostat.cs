using System;

namespace Home;

public class Thermostat : IDevice
{
    public void TurnOn()
    {
        Console.WriteLine("Thermostat is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Thermostat is OFF");
    }

    public void SetTemperature()
    {
        Console.WriteLine("Temperature set");
    }
}