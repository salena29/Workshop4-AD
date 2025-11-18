using System.Runtime.ConstrainedExecution;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object created using default constructor
            Player p1 = new Player();

            // Object created using parameterized constructor
            Player p2 = new Player("Messi", 6, 98);

            // Printing values from p1 (default constructor object)
            Console.WriteLine("\nPlayer 1 Details:");
            Console.WriteLine("Name: " + p1.playerName);
            Console.WriteLine("Level: " + p1.level);
            Console.WriteLine("Health: " + p1.health);

            // Printing values from p2 (parameterized constructor object)
            Console.WriteLine("\nPlayer 2 Details:");
            Console.WriteLine("Name: " + p2.playerName);
            Console.WriteLine("Level: " + p2.level);
            Console.WriteLine("Health: " + p2.health);
        }
    }
}
