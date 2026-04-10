using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

    public abstract class Character
    {
        public string name;
        protected int health = 100;
        public Character() {
            Console.Write("Enter character's name:");
            name=Console.ReadLine();  
        }
        public void take_damage() {
            health -= 5;
            Console.WriteLine("Remaining health of {0} : {1}",name,health);
        }
    }
    public class Hero : Character
    {
        private string SpecialPower;
        public Hero():base() {
            Console.Write("Enter hero's special power:");
            SpecialPower = Console.ReadLine();
        }
    public void Attack(Villian v)
    {
        Console.WriteLine("Hero {0} attacked villian {1}", name,v.name);
        v.take_damage();
    }
    public void AttackMessage()
        {
            Console.WriteLine("Hero "+name+" has special power is "+SpecialPower);
        }

    }
    public class Villian : Character
    {
        private string ThreatLevel;
        public Villian() : base()
        {
            Console.Write("Enter villian's threat level:");
            ThreatLevel = Console.ReadLine();
        }
    public void Attack(Hero h)
    {
        Console.WriteLine("Villian {0} attacked Hero {1}", name,h.name);
        h.take_damage();
    }
    public void AttackMessage()
        {
            Console.WriteLine("Villian "+name+" has threat level is "+ThreatLevel);
        }

    }

