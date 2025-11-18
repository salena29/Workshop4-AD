namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input marks
            Console.Write("Enter marks: ");
            int.TryParse(Console.ReadLine(), out int marks);

            // Input total marks
            Console.Write("Enter total: ");
            int.TryParse(Console.ReadLine(), out int total);

            // Calculate percentage
            double percentage = (double)marks / total * 100;

            // Print result
            Console.WriteLine("Percentage: " + percentage);
        }
    }
}
