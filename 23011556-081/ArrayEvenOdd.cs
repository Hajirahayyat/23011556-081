using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class ArrayEvenOdd
    {
        public static void Run()
        {
            Console.WriteLine("Count Even and Odd Numbers in an Array");
            Console.WriteLine("--------------------------------------");

            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter integer {i + 1} of 10: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.Write("Invalid input. Please enter a valid integer: ");
                }
            }

            int evenCount = 0;
            int oddCount = 0;

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine($"Number of even numbers: {evenCount}");
            Console.WriteLine($"Number of odd numbers: {oddCount}");
        }
    }
}