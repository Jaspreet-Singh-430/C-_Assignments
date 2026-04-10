using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    public class GenericExample
    {
    public List<T> Initialize<T>(T a,T b) { 
    List<T> list = new List<T>();
        list.Add(a);
        list.Add(b);
        return list;
    }
     public void Swap<T>(T a,T b)
    {
        List<T> ls= Initialize(a,b);
        Console.WriteLine("Before Swapping, List elements: ");
        Console.WriteLine(ls[0]+" " + ls[1]);
        T temp;
        temp = ls[0];
        ls[0] = ls[1]; 
        ls[1]=temp;
        Console.WriteLine("After Swapping, List elements: ");
        Console.WriteLine(ls[0] + " " + ls[1]);
    }
    }
