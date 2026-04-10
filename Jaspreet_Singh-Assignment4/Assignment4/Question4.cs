using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    public class Stack<T>
    {
    private T[] stack;
    public Stack() { 
        stack = new T[200];
    }
    private int count = -1;
    public void Push(T item)
    {
        count++;
        stack[count] = item;
        Console.WriteLine(item+" has been pushed into stack");
    }
    public void Pop() {
        if (count < 0)
        throw new ApplicationException("Stack is empty");
        T temp= stack[count];
        count--;
        Console.WriteLine( "\n"+temp+ " is the popped item"); ;
    }
    public void Peek()
    {
        if (count < 0)
            throw new ApplicationException("Stack is empty");
        Console.WriteLine("\nThe top item is "+stack[count]);
        
    }
    public void display()
    {
        Console.WriteLine("The stack is");
        for(int i = 0; i <=count; i++)
            Console.Write(stack[i]+" ");
    }
}
