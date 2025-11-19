using System.Runtime.CompilerServices;
using Week_04_Workshop;

namespace Week_04_Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Student Class Demonstration
            //Instantiate 1st Student objects
            Student student = new Student();
            student.name = "Mandeep";
            student.age = 20;
            student.course = "BIT";

            //Instantiate 2nd Student objects
            Student student1 = new Student();
            student1.name = "Pawal";
            student1.age = 22;
            student1.course = "BIT";


            //Displaying student info
            student.DisplayInfo();
            student1.DisplayInfo();


            // Printing static field
            Console.WriteLine("College Name (Static Field): " + Student.collegeName);


            //Task 2: Calculator Class Demonstration
            //Calcuator 
            Calculator cal = new Calculator();

            //Displaying welcome message
            cal.PrintWelcome();

            //Addition
            int add1 = cal.Add(5, 10);
            Console.WriteLine("Addition: " + add1);


            // Call 1: Optional parameter omitted (num2 defaults to 1)
            int multiplication1 = cal.Multiply(10);
            Console.WriteLine($"Multiplication (Default 1): {multiplication1}");

            // Call 2: Optional parameter explicitly provided
            int multiplication2 = cal.Multiply(10, 5);
            Console.WriteLine($"Multiplication (Explicit 5): {multiplication2}");



            //Task 3: ParameterDemo Class Demonstration
            // Creating new object of ParameterDemo
            ParameterDemo demo = new ParameterDemo();

            // 1. ref method
            int num = 5;
            demo.Increase(ref num);
            Console.WriteLine("Number after increase: " + num);

            // 2. out method
            string fullName;
            demo.GetFullName(out fullName);
            Console.WriteLine("Full Name: " + fullName);

            // 3. params method
            int total = demo.SumAll(1, 3, 5, 7, 9);
            Console.WriteLine("Sum of all numbers: " + total);



            //Task 4: Constructors Demonstration
            //Creating an object using default constructor
            Player player = new Player();

            //Creating an object using parameterized constructor
            Player player1 = new Player("Mandeep", 10, 100);

            //Printing the value of fields using both objects one after another
            Console.WriteLine("Player 1 - Name: " + player.playerName + ", Level: " + player.level + ", Health: " + player.health);


            //Task 5: Enums and Records
            //Enum demonstration
            Console.Write("Input the day (Example: \"Sunday\"): ");
            string inputDay = Console.ReadLine();

            // Use Enum.TryParse for robust input conversion
            if (Enum.TryParse<DayOfWeek>(inputDay, true, out DayOfWeek dayResult))
            {
                // C# 11 switch expression or conditional logic for categorization
                DayType type = dayResult switch
                {
                    DayOfWeek.Friday => DayType.Weekend,
                    DayOfWeek.Saturday => DayType.Weekend,
                    DayOfWeek.Sunday => DayType.Weekend,
                    _ => DayType.Weekday,
                };
                Console.WriteLine($"The input day is classified as: {type}");
            }
            else
            {
                Console.WriteLine("Input parsing failed. Please ensure the day name is valid.");
            }


            //Record demonstration
            // 1. Create initial object
            Book book1 = new Book("The C# Handbook", "A. Senior Architect", 59.99);

            // 2. Create another object using the 'with' expression (copy and mutate)
            // This operation creates a new Book instance, leaving book1 unchanged.
            Book book2 = book1 with { title = "The.NET Guide", price = 85.50 };

            Console.WriteLine($"Original Book 1: {book1}");
            Console.WriteLine($"New Book 2 (Mutated Copy): {book2}");

            // 3. Deconstruct the second object
            var (newTitle, newAuthor, newPrice) = book2;
            Console.WriteLine("Deconstructed Book 2 Details:");
            Console.WriteLine($"- Title: {newTitle}, Author: {newAuthor}, Price: ${newPrice}");



            //Task 6: Debugging & Type Casting Demo

            int marks;
            int total_mark;

            // 1. Input Retrieval and Robust Parsing

            Console.Write("Enter Marks (Integer): ");
            string marksInput = Console.ReadLine();

            Console.Write("Enter Total Marks (Integer, non-zero): ");
            string totalInput = Console.ReadLine();

            // Int32.TryParse attempts to convert the string input to an integer. 
            // It returns 'true' on success and populates the 'out' parameter ('marks' or 'total').
            // It is used here defensively to prevent crashes (exceptions) if the user enters non-numeric text.
            // We also check if 'total' is zero to prevent a DivisionByZeroException.
            if (!Int32.TryParse(marksInput, out marks) ||
               !Int32.TryParse(totalInput, out total_mark) ||
                total_mark == 0)
            {
                Console.WriteLine("Error: Please ensure both entries are valid integers and 'Total' is not zero.");
                // Stop execution if input validation fails
                return;
            }

            // 2. Demonstration of the Integer Division Pitfall

            // Set breakpoint 1 here in your IDE to inspect variable states before calculation.

            // This is the **INCORRECT** calculation due to implicit integer arithmetic.
            // Since 'marks' and 'total' are both integers, C# performs integer division (e.g., 85 / 100 = 0).
            // The decimal part is truncated *before* multiplication by 100.
            double percentageIncorrect = marks / total_mark * 100;

            // Set breakpoint 2 here in your IDE to inspect the result (which will be 0.0).

            Console.WriteLine($"\nInput: Marks={marks}, Total={total_mark}");
            Console.WriteLine($"Calculated Percentage (Incorrectly): {percentageIncorrect}%");
            Console.WriteLine("Issue Observed: The result is incorrect because C# performed integer division, resulting in truncation (e.g., 85/100 -> 0).");

            // 3. Correction Strategy: Explicit Type Promotion

            // This is the **CORRECT** calculation.
            // By explicitly casting 'marks' to 'double', C# forces floating-point division 
            // for the entire expression, preventing truncation of the result.
            double percentageCorrect = (double)marks / total_mark * 100;

            Console.WriteLine($"\nCalculated Percentage (Corrected): {percentageCorrect}%");
            Console.WriteLine("Correction Applied: Explicit casting to (double) was used to ensure floating-point arithmetic.");

        }
    }
}