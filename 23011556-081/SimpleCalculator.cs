using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_081
{
    public class SimpleCalculator
    {
        public static void Run()
        {
            Console.WriteLine("---- Simple Calculator ----");

            Console.Write("Ent.. 1 number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ent.. 2 number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Choose operation (+, -, *, /): ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "+":
                    Console.WriteLine($"Result: {num1 + num2}");
                    break;

                case "-":
                    Console.WriteLine($"Result: {num1 - num2}");
                    break;

                case "*":
                    Console.WriteLine($"Result: {num1 * num2}");
                    break;

                case "/":
                    if (num2 == 0)
                        Console.WriteLine("Cannot divide by zero.");
                    else
                        Console.WriteLine($"Result: {num1 / num2}");
                    break;

                default:
                    Console.WriteLine("Invalid operator.");
                    break;
            }
        }
    }
}
