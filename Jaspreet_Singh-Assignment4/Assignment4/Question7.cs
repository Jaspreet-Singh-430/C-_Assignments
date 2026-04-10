using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
interface IRentable
{
    void Rent(int days);
}
    public class Vehicle
    {
    public delegate void RentalTrigger(int vehicleId,string brand,float cost);
    
    protected int vehicleId;
    protected string brand;
    protected float dailyRate;
    protected float cost;
    public Vehicle(int vehicleId, string brand, float dailyRate)
    {
        this.vehicleId = vehicleId;
        this.brand = brand;
        this.dailyRate = dailyRate;
    }

    public virtual void DisplayDetails() { 
    
    }
    public virtual float Rent(int days)
    {
        return 0.0f;
    }
}
public class Car : Vehicle
{
    public event RentalTrigger RentalProcessed;
    private int seatingcapacity;
    public Car(int vehicleId, string brand, float dailyRate,int seatingcapacity):base(vehicleId, brand,dailyRate)
    {
        this.seatingcapacity = seatingcapacity;
    }
    public override void DisplayDetails() {
        Console.WriteLine("Car details:");
        Console.WriteLine("vehicleId : " + vehicleId);
        Console.WriteLine("brand : " + brand);
        Console.WriteLine("dailyRate : " + dailyRate);
        Console.WriteLine("seating capacity : " + seatingcapacity);
    }
    public override float Rent(int days)
    {
        cost=dailyRate* days;
        RentalProcessed?.Invoke(vehicleId, brand, cost);
        return cost;
    }
}
public class Bike : Vehicle
{
    public event RentalTrigger RentalProcessed;
    private float EngineCC;
    public Bike(int vehicleId, string brand, float dailyRate, float EngineCC) : base(vehicleId, brand, dailyRate)
    {
        this.EngineCC = EngineCC;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine("Bike details:");
        Console.WriteLine("vehicleId : "+vehicleId);
        Console.WriteLine("brand : "+brand);
        Console.WriteLine("dailyRate : "+dailyRate);
        Console.WriteLine("EngineCC : "+EngineCC);
    }
    public override float Rent(int days)
    {
        if (days > 5)
            cost = dailyRate * days * 95 / 100;
        else 
            cost = dailyRate * days;
        RentalProcessed?.Invoke(vehicleId, brand, cost);
        return cost;
    }
}
public class Truck : Vehicle
{
    public event RentalTrigger RentalProcessed;
    private float WeightCapacity;
    public Truck(int vehicleId, string brand, float dailyRate, float WeightCapacity) : base(vehicleId, brand, dailyRate)
    {
        this.WeightCapacity = WeightCapacity;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine("Bike details:");
        Console.WriteLine("vehicleId : " + vehicleId);
        Console.WriteLine("brand : " + brand);
        Console.WriteLine("dailyRate : " + dailyRate);
        Console.WriteLine("weight capacity : " + WeightCapacity);
    }
    public override float Rent(int days)
    {
        cost=dailyRate*days + WeightCapacity*0.1f;
        RentalProcessed?.Invoke(vehicleId, brand, cost);
        return cost;
    }
}
public class StimulateRental
{
    public StimulateRental() { }
    public void ShowRentalDetails(int vid,string brd,float cst)
    {
        Console.WriteLine("Rental Cost of vehicle brand {0} with id {1} is {2}$",brd,vid,cst);
    }
}