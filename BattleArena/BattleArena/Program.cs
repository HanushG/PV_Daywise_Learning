

Character hero1 = new Character();
hero1.Name = "Arjun";
Character hero2=new Character();
hero2.Name = "Maya";
Console.WriteLine($"{hero1.Name} - HP: {hero1.Health}");
Console.WriteLine($"{hero2.Name} - HP: {hero2.Health}");

Character hero3 = new Character("Arjun");
Console.WriteLine($"{hero3.Name} joined! HP: {hero3.Health} ");
//hero3.Health = 999;   Throws error for inaccessible accessor.

Warrior w = new("Thor");
Mage m = new("Merlin");
w.HeavySlash();
m.CastFireball();

List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("Smaug")
};
foreach(Character c in squad)
{
    c.Attack();
    if (c is IFlyable flyer) flyer.Fly();
    c.TakeDamage(25);
    Console.WriteLine($"HP left:- {c.Health}");
}

