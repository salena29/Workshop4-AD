namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create Calculator object
            Calculator cal = new Calculator();

            // Call PrintWelcome
            cal.PrintWelcome();

            // Call Add method
            int sum = cal.Add(15, 20);
            Console.WriteLine("Addition Result: " + sum);

            // Call Multiply method (with two parameters)
            int product1 = cal.Multiply(4, 7);
            Console.WriteLine("Multiplication Result (4 * 7): " + product1);

            // Call Multiply method using default value (num2 = 1)
            int product2 = cal.Multiply(6);
            Console.WriteLine("Multiplication Result (6 * default): " + product2);
        }
    }
}
