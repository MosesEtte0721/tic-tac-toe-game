namespace Greetings;

public class HelloWorld
{
    
    public static void SayHello( string args)
    {
        Console.WriteLine($"{args ?? "No arguments provided."}\t\tNice look there");
    }


}


