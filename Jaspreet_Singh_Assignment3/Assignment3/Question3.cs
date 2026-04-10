using System;
using System.IO;
public class Stock
{
    public delegate void ThresholdPrice();
    public static event ThresholdPrice OnPriceThresholdReached;
    private static int price = 20;
    private static int threshold;
    public static int Price
    {
        get { return price; }
    }
    //dynamically prompting user to enter threshold value
    public static void setThreshold()
    {
        Console.Write("Enter threshold value: ");
        threshold = int.Parse(Console.ReadLine());
    }
    
    //defining a method that conditionally raises an event
    public static int? IncreasePrice(int inc)
    {
        price += inc;
        if (price > threshold)
        {
            OnPriceThresholdReached?.Invoke();
            return null;
        }
        else
        {
            Console.WriteLine("New Price is " + price);
            return 0;
        }
    }
}
public class AlertUser
{
    public AlertUser()
    {
        Stock.OnPriceThresholdReached += Notify;
    }
    public void Notify()
    {
        Console.WriteLine("Price limit has been exceeded");
    }
}

public class Logger
{
    public Logger()
    {
        Stock.OnPriceThresholdReached += logEvent;
    }
    public void logEvent()
    {
        //log.txt will be created in .\Assignment3\Assignment3\bin\Debug\net8.0
        File.AppendAllText("log.txt", "Price limit crossed on " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + "\n");
    }
}