using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class ArrayMaxMin
    {
        public static void Run()
        {
            Console.WriteLine("Find Maximum and Minimum in an Array");
            Console.WriteLine("------------------------------------");

            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter integer {i + 1} of 10: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.Write("Invalid input. Please enter a valid integer: ");
                }
            }

            int max = numbers[0];
            int min = numbers[0];

            foreach (int num in numbers)
            {
                if (num > max)
                    max = num;
                if (num < min)
                    min = num;
            }

            Console.WriteLine($"Maximum value is {max}");
            Console.WriteLine($"Minimum value is {min}");
        }
    }
}