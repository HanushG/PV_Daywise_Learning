class Character
{
    public string Name;
    public int Health { get ; private set ;}= 100;

    public Character(string name)
    {
        Name = name;
    }
    public Character()
    {

    }
    public void TakeDamage(int damage)
    {
        if (damage < 0) return;
        Health -= damage;
    }
    public virtual void Attack() =>
        Console.WriteLine($"{Name} attacks!");
    
    public  void Attack(int power) =>
        Console.WriteLine($"{Name} deals {power} dmg!");


}