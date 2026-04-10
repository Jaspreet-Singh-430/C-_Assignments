using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Emit;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
    public abstract class Course
    {
    protected string name;
    protected string instructor;
    protected int duration;
    public Course(string n,string ins,int dur)
    {
       name = n;
        instructor = ins;
        duration = dur;   
    }
    public abstract void showDetail();
    public abstract void Cost();

}
public class ProgrammingCourse : Course {
    private string language;
    private string level;
    public ProgrammingCourse(string n,string ins,int dur,string language,string level):base(n,ins,dur)
    {
        this.language = language;
        this.level = level;
    }
    public override void Cost()
    {
        double cost = duration * 4300;
        Console.WriteLine("Cost of {0} is {1}",name,cost);
    }
    public override void showDetail() {

        Console.WriteLine("Details of course {0} are", name);
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"instructor :{instructor}");
        Console.WriteLine($"duration :{duration}");
        Console.WriteLine($"language :{language}");
        Console.WriteLine($"level :{level}");
    }
}
public class DesignCourse : Course
{
    private string software;
    private string toolset;
    public DesignCourse(string n, string ins, int dur, string software, string toolset) : base(n, ins, dur)
    {
        this.software = software;
        this.toolset = toolset;
    }
    public override void Cost()
    {
        double cost = duration * 5000+100;
        Console.WriteLine("Cost of {0} is {1}", name, cost);
    }
    public override void showDetail()
    {

        Console.WriteLine("Details of course {0} are", name);
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"instructor :{instructor}");
        Console.WriteLine($"duration :{duration}");
        Console.WriteLine($"language :{software}");
        Console.WriteLine($"level :{toolset}");
    }
}
public class BusinessCourse : Course
{
    private string target_aud;
    private string outcome;
    public BusinessCourse(string n, string ins, int dur, string target_aud , string outcome) : base(n, ins, dur)
    {
        this.target_aud = target_aud;
        this.outcome = outcome;
    }
    public override void Cost()
    {
        double cost = duration * 5200+20;
        Console.WriteLine("Cost of {0} is {1}", name, cost);
    }
    public override void showDetail()
    {

        Console.WriteLine("Details of course {0} are", name);
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"instructor :{instructor}");
        Console.WriteLine($"duration :{duration}");
        Console.WriteLine($"language :{target_aud}");
        Console.WriteLine($"level :{outcome}");
    }
}
