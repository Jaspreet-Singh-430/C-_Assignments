using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    public class StringReverseByQueue
    {
    public string word;
    public StringReverseByQueue() {
        Console.WriteLine("Enter the word: ");
        word=Console.ReadLine();
        int len = word.Length;
        Queue<char> queue=new Queue<char>();
        for(int i=word.Length-1;i>=0;i--)
            queue.Enqueue(word[i]);
        word = "";
        Console.WriteLine(word);
        
        for (int i = 0; i < len; i++)
        {
            word += queue.Dequeue();
        }
        Console.WriteLine(word);
    }
    }
