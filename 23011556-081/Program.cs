using _23011556_081;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Visual Programming Exercises - C#");
            Console.WriteLine("==================================\n");

            EvenOdd.Run();
            Console.WriteLine("\n--------------------\n");

            SimpleCalculator.Run();
            Console.WriteLine("\n--------------------\n");

            GradeEvaluator.Run();
            Console.WriteLine("\n--------------------\n");

            SumOfNaturalNumbers.Run();
            Console.WriteLine("\n--------------------\n");

            MultiplicationTable.Run();
            Console.WriteLine("\n--------------------\n");

            FactorialCalculator.Run();
            Console.WriteLine("\n--------------------\n");

            ReverseNumber.Run();
            Console.WriteLine("\n--------------------\n");

            ArrayMaxMin.Run();
            Console.WriteLine("\n--------------------\n");

            ArrayEvenOdd.Run();
            Console.WriteLine("\n--------------------\n");

            ArraySearch.Run();
            Console.WriteLine("\nAll exercises completed.");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}