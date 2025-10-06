using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class ReverseNumber
    {
        public static void Run()
        {
            Console.WriteLine("Reverse a Number");
            Console.WriteLine("----------------");

            Console.Write("Enter an integer: ");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                int originalNumber = number;
                int reversed = 0;

                while (number != 0)
                {
                    int digit = number % 10;
                    reversed = reversed * 10 + digit;
                    number /= 10;
                }

                Console.WriteLine($"reverse of {originalNumber} is {reversed}.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}