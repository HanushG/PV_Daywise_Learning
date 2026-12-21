using System.Security;

class character{
    public string name;
    public string charType;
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



class warriors : character, Iwalk, Iattack{
    public warriors(string? name=null){
        if(name!=null){
            this.name=name;
        }
        else this.name="Guest";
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


class dragon : character, Ifly, Iattack, Iheal{
    public dragon(string? name=null){
        if(name!=null){
            this.name=name;
        }
        else this.name="Guest";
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


class healer : character, Iwalk, Iheal{
    
    public healer(string? name=null){
        if(name!=null){
            this.name=name;
        }
        else this.name="Guest";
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


class mage : character, Ifly, Iwalk, Iheal, Iattack{
    public mage(string? name=null){
        if(name!=null){
            this.name=name;
        }
        else this.name="Guest";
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
        var ch1=new warriors();
        ch1.attack();
        var ch2=new dragon("Akash");
        ch2.attack();
        var ch3=new healer("Anushree");
        ch3.heal();
        var ch4=new mage("Aahana");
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

    }
}