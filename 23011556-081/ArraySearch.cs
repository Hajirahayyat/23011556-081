using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class ArraySearch
    {
        public static void Run()
        {
            Console.WriteLine("Search Element in an Array");
            Console.WriteLine("--------------------------");

            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Enter integer {i + 1} of 10: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.Write("Invalid input. Please enter a valid integer: ");
                }
            }

            Console.Write("Enter a number to search in the array: ");
            if (int.TryParse(Console.ReadLine(), out int target))
            {
                bool found = false;
                foreach (int num in numbers)
                {
                    if (num == target)
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                    Console.WriteLine($"{target} exists in the array.");
                else
                    Console.WriteLine($"{target} does not exist in the array.");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}