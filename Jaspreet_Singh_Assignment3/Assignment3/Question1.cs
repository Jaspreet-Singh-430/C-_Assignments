using System;
public class SendMessage
{
    public delegate void MessageEvent(string msg);
    public event MessageEvent OnMessageReceived;
    private string message;
    public SendMessage()
    {
        Console.WriteLine("Write your Message :");
        message = Console.ReadLine();
    }
    //Getter Property
    public string Message
    {
        get { return message; }
    }
    //Method raising event OnMessageReceived
    public void OnSendingMessage(string msg)
    {
        Console.WriteLine("Sending your message...");
        OnMessageReceived?.Invoke(msg);
    }
}
public class ReceiveMessage
{
    //defining subscriber method
    public void Respond(string msg)
    {
        Console.WriteLine("Your Received message is : ");
        Console.WriteLine(msg);
    }
}