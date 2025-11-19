using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_04_Workshop
{
    internal class Calculator
    {
        //Task 2: Create a Calculator class with methods PrintWelcome, Add, and Multiply.
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method to add two integers
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method to multiply two integers keeping num2 an optional parameter with a default value of 1 
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}