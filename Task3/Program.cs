namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create object
            ParameterDemo demo = new ParameterDemo();

            // Call Increase(ref int)
            int value = 24;
            demo.Increase(ref value);
            Console.WriteLine("Value after Increase: " + value);

            // Call GetFullName(out string)
            demo.GetFullName(out string fullName);
            Console.WriteLine("Full Name: " + fullName);

            // Call SumAll(params int[])
            int total = demo.SumAll(2, 12, 15, 21);
            Console.WriteLine("Sum of All Numbers: " + total);
        }
    }
}
