using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class EvenOdd
    {
        public static void Run()
        {
            Console.Write("Enter number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
                Console.WriteLine($"{number} is Even.");
            else
                Console.WriteLine($"{number} is Odd.");
        }
    }
}
