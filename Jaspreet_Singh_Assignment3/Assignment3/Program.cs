// See https://aka.ms/new-console-template for more information
//Output Code of Question 1
Console.WriteLine("Output Code of Question 1");
SendMessage sm = new SendMessage();
ReceiveMessage rm = new ReceiveMessage();
sm.OnMessageReceived += rm.Respond;
sm.OnSendingMessage(sm.Message);
Console.WriteLine();

// Output Code of Question 2
Console.WriteLine("Output Code of Question 2");
Operation op = new Operation();
MathematicalOperation mul = new MathematicalOperation(op.Multiply);
MathematicalOperation div = new MathematicalOperation(op.Divide);
MathematicalOperation mod = new MathematicalOperation(op.Modulus);
Console.WriteLine("The multiplication result is " + mul(2, 3));
Console.WriteLine("The divison result is " + div(7, 3));
Console.WriteLine("The modulus result is " + mod(17, 3));
Console.WriteLine(mod(2, 0));
Console.WriteLine();

// Output Code of Question 3
Console.WriteLine("Output Code of Question 3");
char c;
AlertUser user = new AlertUser();
Logger log = new Logger();
Stock.setThreshold();
Console.WriteLine("Current Price is " + Stock.Price);
do
{
    if (Stock.IncreasePrice(10) == null)
        break;
    Console.WriteLine("Press c to continue");
    c = Console.ReadLine()[0];
}
while (c == 'c');
Console.WriteLine();

// Output Code of Question 4
Console.WriteLine("Output Code of Question 4");
Admin admin = new Admin("sam");
Customer cus1 = new Customer("karl", admin);
Customer cus2 = new Customer("max", admin);
admin.OnSendingNotification();