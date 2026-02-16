using System;

// namespace of your project - keeps all classes together
namespace TestApp
{
    // class - Program class, keeps all methods and variables pertaining to a specific class.
    internal class Program
    {

        // Main Metod runs the program
        // without Main, your program will not run.
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string mySting = "Whatever I WAnt!";

            // DATATYPE VariableName = Value;

            // Prints to console a message asking user for name
            Console.WriteLine("What is thou name, traveler?");
            string playerName = Console.ReadLine(); // Gets input from user and saves it to a string variable
            Console.WriteLine("What be thou surname?"); // Asks user for last name
            string lastName = Console.ReadLine(); // Gets input from user and saves it to a string variable.

            // String Concatenation - Adds variables to string
            Console.WriteLine("Well howdy partner " + playerName + " " + lastName);

            // String Interpolation - Inserts variabls into string. Must have $ before ""
            Console.WriteLine($"Well howdy partner {playerName} {lastName}");

        }
    }
}
