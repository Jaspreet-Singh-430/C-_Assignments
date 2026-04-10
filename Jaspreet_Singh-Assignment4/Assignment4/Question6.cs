using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    public class UniqueElementOccurence<T>
    {
    private List<T> list;
    
    public UniqueElementOccurence(T[] arr)
    {
        list = new List<T>();
        foreach (T item in arr) {
            list.Add(item);
        }
    }
    public void DisplayList()
    {
        foreach (T item in list)
         Console.WriteLine(item);
    }
    public void CalculateOccurence()
    {
        Dictionary<T,int> dic = new Dictionary<T,int>();
        foreach(T item in list)
        {
            if(!dic.ContainsKey(item))
                dic.Add(item, 1);
            else dic[item]++;
        }
        foreach(T item in dic.Keys)
        {
            Console.WriteLine(item+"              " + dic[item]);
        }
    }

}

