using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
    public class Player
    {
    private string name;
    private int health;
    private int level;
    public Player(string name, int health, int level)
    {
        this.name = name;
        this.health = health;
        this.level = level;
    }

    //public string Name { get { return name; } set { name = value; } }
    //public int Health { get { return health; } set { health = value; } }
    //public int Level { get { return level; } set { level = value; } }
    public string getName()
    {
        return name;
    }
    public int getHealth()
    {
        return health;
    }
    public int getLevel()
    {
        return level;
    }
    public void LevelUp()
    {
        level += 1;
        Console.WriteLine("Player {0} reached to level {1}",name,level);
    }
    }

