using System.Security;

class Character{
    public string name="Guest";
    public string charType="";
    public int health;
    public bool combatType; //true:- attack, false:- defense
    public bool isAlive=true;
    public void move(){
            Console.WriteLine("Character is moving");
    } 
    
    public void dead()
    {
        isAlive=false;
    }

   
}

interface Iwalk{
    void walk();
}

interface Ifly{
    void fly();
}

interface Iheal
{
    void heal();
}

interface Iattack
{
    void attack();
}



class Warriors : Character, Iwalk, Iattack{
    public Warriors(string? name=null){
        if(name!=null){
            this.name=name;
        }
        charType="Warrior";
        health=500;
        combatType=true;
    } 
    public void walk()
    {
        Console.WriteLine("Warrior walking.");
    }
    public void attack()
    {
        Console.WriteLine("Warrior attacking.");
    }   
    public void attack(string weapon)
    {
        Console.WriteLine($"Warrior attacking, with {weapon}");
    }


}


class Dragon : Character, Ifly, Iattack, Iheal{
    public Dragon(string? name=null){
        if(name!=null){
            this.name=name;
        }
        charType="Dragon";
        health=700;
        combatType=true;
    }
    public void fly()
    {
        Console.WriteLine("Dragon flying.");
    }
    public void heal()
    {
        Console.WriteLine("Healing self");
    }
    public void attack()
    {
        Console.WriteLine("Dragon attacking.");
    }   
}


class Healer : Character, Iwalk, Iheal{
    
    public Healer(string? name=null){
        if(name!=null){
            this.name=name;
        }
        charType="Healer";
        health=200;
        combatType=false;
    }
    public void walk()
    {
        Console.WriteLine("Healer walking.");
    }
    public void heal()
    {
        Console.WriteLine("Healing self");
    }
    public void heal(string character)
    {
        Console.WriteLine($"Healing {character}");
    }
}


class Mage : Character, Ifly, Iwalk, Iheal, Iattack{
    public Mage(string? name=null){
        if(name!=null){
            this.name=name;
        }
        charType="Mage";
        health=300;
        combatType=true;
    }
    public void walk()
    {
        Console.WriteLine("Mage walking.");
    }
    public void fly()
    {
        Console.WriteLine("Mage flying.");
    }
    public void heal()
    {
        Console.WriteLine("Healing self");
    }
    public void heal(string character)
    {
        Console.WriteLine($"Healing {character}");
    }
    public void attack()
    {
        Console.WriteLine("Mage attacking.");
    }   
}



class Program
{
    public static void Main()
    {
        var ch1=new Warriors();
        ch1.attack();
        var ch2=new Dragon("Akash");
        ch2.attack();
        var ch3=new Healer("Anushree");
        ch3.heal();
        var ch4=new Mage("Aahana");
        ch4.heal("warrior");
        Console.WriteLine($"character 1:-\nName:-{ch1.name}\nType:-{ch1.charType}\nHealth:-{ch1.health}");
        Console.WriteLine($"character 2:-\nName:-{ch2.name}\nType:-{ch2.charType}\nHealth:-{ch2.health}");
        Console.WriteLine($"character 3:-\nName:-{ch3.name}\nType:-{ch3.charType}\nHealth:-{ch3.health}");
        Console.WriteLine($"character 4:-\nName:-{ch4.name}\nType:-{ch4.charType}\nHealth:-{ch4.health}");

// Arrays:- 
    int [] prices={450,120,890,300};
    foreach(int price in prices)
        {
            Console.Write($"{price}\t");
        }
    prices.Sort();
    Array.Reverse(prices);  //for reversing
    Console.WriteLine();
    foreach(int price in prices)
        {
            Console.Write($"{price}\t");
        }
    Console.WriteLine();
    Console.WriteLine($"The highest price is :- {prices[0]}");
    
    var cities =new List<string>{"Jaipur","Delhi","Mumbai"};
    Console.WriteLine($"Total Cities:- {cities.Count}");

    foreach(string city in cities)
        {
            Console.WriteLine($"- {city}");
        }
    cities.Add("Surat");
    cities.Remove("Delhi");
    foreach(string city in cities)
        {
            Console.WriteLine($"- {city}");
        }

//LIST:-
    var studentScores= new Dictionary<string, int>
    {
        {"Aarav",88},
        {"Priya",94}
    };
    foreach(var entry in studentScores)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}" );
        }
    // {Unhandled exception. System.ArgumentException: An item with the same key has already been added. Key: Aarav}    studentScores.Add("Aarav",34);


    }
}