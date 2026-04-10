using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class MergeSortedArray
{
        private List<int> list = new List<int>();
    private int[] result;
    public MergeSortedArray(int[] a, int[] b)
    {
        Console.WriteLine(a.Count()+" "+b.Count());
        for (int i = 0; i < a.Count(); i++)
        {
            if (!list.Contains(a[i]))
                list.Add(a[i]);
        }
        for (int i = 0; i < b.Count(); i++)
        {
            if (!list.Contains(b[i]))
                list.Add(b[i]);
        }

        //sort list
        if(a.Count()>b.Count())
        result = new int[a.Count()];
        else result = new int[b.Count()];
        int n = 0;
        foreach(int item in list)
        result[n++]=item;
        for(int j=0;j<result.Count()-1;j++)
        {
            for(int k=0;k< result.Count() - 1-j;k++)
            {
                if (result[k] > result[k+1])
                {
                int temp;
                temp = result[k];
                result[k]=result[k+1];
                result[k+1]=temp;
                }
            }
        }
        //foreach(int i in list)
        //    Console.WriteLine(i);
    }
    public int[] getMergeSortedArray()
    {
        return result;
    }
}