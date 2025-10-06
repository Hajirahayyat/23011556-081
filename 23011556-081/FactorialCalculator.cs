using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class FactorialCalculator
    {
        public static void Run()
        {
            Console.WriteLine("Factorial Calculator");
            Console.WriteLine("--------------------");

            Console.Write("Enter a non-negative integer: ");
            if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
            {
                int factorial = 1;
                int counter = number;

                while (counter > 1)
                {
                    factorial *= counter;
                    counter--;
                }

                Console.WriteLine($"factorial of {number} is {factorial}.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a non-negative integer.");
            }
        }
    }
}