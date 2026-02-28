using System;

namespace Home;

public class Lock : IDevice
{
    public void TurnOn()
    {
        Console.WriteLine("Lock system is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Lock system is OFF");
    }

    public void LockDoor()
    {
        Console.WriteLine("Door locked");
    }
}
