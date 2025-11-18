namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Asking user for day
            Console.Write("Enter a day (e.g., Sunday): ");
            string day = Console.ReadLine().Trim().ToLower();

            DayType result;

            // Weekend if Friday or Saturday
            if (day == "friday" || day == "saturday")
            {
                result = DayType.Weekend;
            }
            else
            {
                result = DayType.Weekday;
            }

            Console.WriteLine($"It is: {result}");

            // --- Working with Records ---
            Book book1 = new Book("Programming", "Rohan Thapa", 25.00);

            // Create another book using 'with' to change title and price
            Book book2 = book1 with { title = "Database", price = 35.00 };

            // Print first book
            Console.WriteLine("\nBook 1:");
            Console.WriteLine(book1);

            // Deconstruct second book
            var (title, author, price) = book2;

            Console.WriteLine("\nDeconstructed Book 2:");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");
        }
    }
}
