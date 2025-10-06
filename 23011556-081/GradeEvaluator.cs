using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class GradeEvaluator
    {
        public static void Run()
        {
            Console.WriteLine("---- Grade Evaluator ----");

            Console.Write("Ent.. marks (0–100): ");
            if (int.TryParse(Console.ReadLine(), out int marks))
            {
                if (marks < 0 || marks > 100)
                {
                    Console.WriteLine("Error: Marks must be between 0 and 100.");
                    return;
                }

                if (marks >= 85)
                    Console.WriteLine("Grade: A");
                else if (marks >= 70)
                    Console.WriteLine("Grade: B");
                else if (marks >= 55)
                    Console.WriteLine("Grade: C");
                else if (marks >= 40)
                    Console.WriteLine("Grade: D");
                else
                    Console.WriteLine("Grade: F");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter numeric marks.");
            }
        }
    }
}