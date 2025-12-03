using System;
namespace PoängRäkning;
public static class Program
{
    static void Main(string[] args)
    {
        while(true)
        {
            Console.WriteLine("Hur många spelare deltar?");
            int numberPlayers = Int32.Parse(Console.ReadLine());
            Random rng = new();

            int previousMax = 0;
            int playerWithMax = 0;
            for (int i = 0;  numberPlayers > i; i++)
            {
                int randomNum = rng.Next(0, 101);
                if (previousMax < randomNum)
                {
                    previousMax = randomNum;
                    playerWithMax = i;
                }
            }
            Console.WriteLine($"Spelare {playerWithMax} fick {previousMax} vilket var den högsta poängen! ");
        }
    }
}