using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class SumOfNaturalNumbers
    {
        public static void Run()
        {
            Console.WriteLine("---- Sum of Natural Numbers ----");

            Console.Write("Enter a +ive integer n: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                int sum = 0;
                for (int i = 1; i <= n; i++)
                {
                    sum += i;
                }
                Console.WriteLine($"The sum of natural numbers from 1 to {n} is: {sum}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }
        }
    }
}