using System;
public delegate int? MathematicalOperation(int x, int y);
class Operation
{
    public int? Multiply(int x, int y)
    {
        return x * y;
    }
    public int? Divide(int x, int y)
    {
        try
        {
            return x / y;
        }
        catch (Exception)
        {
            Console.WriteLine("Divide by zero is not possible");
            return null;
        }
    }
    public int? Modulus(int x, int y)
    {
        try
        {
            return x % y;
        }
        catch (Exception)
        {
            Console.WriteLine("Divide by zero is not possible");
            return null;
        }
    }
}