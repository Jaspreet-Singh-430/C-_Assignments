using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class GroupStringsByLength
{
    private string sentence;
    public GroupStringsByLength(string sentence)
    {
        this.sentence = sentence;
    }
    public void GroupByLength()
    {
        //List<string> ls
        Dictionary<int,List<string>> dict=new Dictionary<int, List<string>>();
        string[] words=sentence.Split(' ');
        foreach (string word in words) { 
                 if(!dict.ContainsKey(word.Length)) {
                List<string> lst = new List<string>();
                lst.Add(word);
                dict.Add(word.Length,lst);
            }
            else
            {
                dict[word.Length].Add(word);

            }
        }
        foreach (int word in dict.Keys)
        {
            Console.WriteLine(word+"    " + string.Join(',',dict[word]));
        }
    }
}

