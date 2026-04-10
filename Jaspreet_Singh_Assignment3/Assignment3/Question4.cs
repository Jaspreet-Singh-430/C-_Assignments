using System;
using System.Threading;
public class User
{
    protected string name;
    public User(string name)
    {
        this.name = name;
    }
}
public class Admin : User
{
    public delegate void NotificationSystem(string notification, string senderName);
    public event NotificationSystem OnNotificationReceived;
    string notification;
    public Admin(string n) : base(n) { }
    public void OnSendingNotification()
    {
        Console.WriteLine("Admin " + name + " Create a notification :");
        notification = Console.ReadLine();
        Console.WriteLine("Sending ...");
        Thread.Sleep(2000);
        OnNotificationReceived?.Invoke(notification, name);
    }
}
public class Customer : User
{
    public Customer(string n, Admin ad) : base(n)
    {
        ad.OnNotificationReceived += Notify;
    }
    public void Notify(string notf, string sname)
    {
        Console.WriteLine(name + ", You have got New notification from " + sname + "\n" + notf);
    }
}