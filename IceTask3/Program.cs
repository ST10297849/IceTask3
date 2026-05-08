class IceTask3
{
    static void Main()
    {
        var b = new Bird();

        Console.WriteLine("Enter English Name");
        b.english = Console.ReadLine();

        Console.WriteLine("Enter Latin Name");
        b.latin = Console.ReadLine();

        Console.WriteLine("When did you see it?");
        b.date = Console.ReadLine();

    }
}

        
