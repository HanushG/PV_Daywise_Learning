class Dragon: Character, IFlyable
{
    public Dragon(string name): base(name) { }
    public override void Attack() =>
        Console.WriteLine($"{Name} breathes fire!");
    public void Fly() =>
        Console.WriteLine($"{Name} takes flight!");
    //if we comment out fly then an error of 'Dragon doens't implement interface members' will appear
}