using System;
using System.Collections.Generic;
interface IVehicle
{
    void StartEngine();
    void StopEngine();
}

    public class Car:IVehicle
    {
    private string veh = "ferrari";
    public void StartEngine() {
        Console.WriteLine("{0} Car's engine started",veh);
    }
    public void StartEngine(int speed)
    {
        Console.WriteLine("{0} Car's engine started with speed {1} km/h", veh,speed);
    }
    public void StopEngine()
    {
        Console.WriteLine("{0} Car's engine stopped",veh);
    }
}
public class Bike : IVehicle
{
    private string veh = "pulsar";
    public void StartEngine()
    {
        Console.WriteLine("{0} Bike's engine started", veh);
    }
    public void StartEngine(int speed)
    {
        Console.WriteLine("{0} Bike's engine started with speed {1} km/h", veh,speed);
    }
    public void StopEngine()
    {
        Console.WriteLine("{0} Bike's engine stopped", veh);
    }
}
