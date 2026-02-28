using System;

namespace Home;

public class Lamp : IDevice
{
    public void TurnOn()
    {
        Console.WriteLine("Lamp is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Lamp is OFF");
    }

    public void ChangeBrightness()
    {
        Console.WriteLine("Lamp brightness changed");
    }
}
