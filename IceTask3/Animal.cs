using System;

class Bird
{
    public string english;
    public string latin;
    public string date;

    public void Show()
    {
        Console.WriteLine("English: " + english);
        Console.WriteLine("Latin: " + latin);
        Console.WriteLine("Seen: " + date);
    }
}