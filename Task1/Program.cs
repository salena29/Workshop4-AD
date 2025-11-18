namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create two Student objects
            Student student1 = new Student();
            Student student2 = new Student();

            // Assign values to instance fields for student1
            student1.Name = "Navraj Sigdel";
            student1.Age = 24;
            student1.Course = "Computer Science";

            // Assign values to instance fields for student2
            student2.Name = "Salena Tamang";
            student2.Age = 22;
            student2.Course = "Information Technology";

            // Display instance field values
            Console.WriteLine("Student 1 Details:");
            Console.WriteLine($"Name: {student1.Name}, Age: {student1.Age}, Course: {student1.Course}\n");

            Console.WriteLine("Student 2 Details:");
            Console.WriteLine($"Name: {student2.Name}, Age: {student2.Age}, Course: {student2.Course}\n");

            // Print static field
            Console.WriteLine("School Name: " + Student.School);
        }
    }
}
