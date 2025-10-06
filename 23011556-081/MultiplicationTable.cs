using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class MultiplicationTable
    {
        public static void Run()
        {
            Console.WriteLine("---- Multiplication Table ----");

            Console.Write("Enter a number to print its multiplication table (up to 10): ");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine($"Multiplication table of {number}:");
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{number} x {i} = {number * i}");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}
