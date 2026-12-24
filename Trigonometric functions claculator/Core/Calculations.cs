using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrigonometricFunctionsCalculator.Core
{
    public class Calculations
    {
        public static void TrigonometricCalculations()
        {
            string[] parts = Console.ReadLine()
                .ToLower()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            double angle = double.Parse(parts[1]);
            angle = angle * Math.PI / 180;

            switch (parts[0])
            {

                case "sin":

                    Console.WriteLine(Math.Sin(angle));
                    break;
                case "cos":
                    Console.WriteLine(Math.Cos(angle));
                    break;
                case "tan":
                    Console.WriteLine(Math.Tan(angle));
                    break;
                case "cotan":
                    Console.WriteLine(Math.Cos(angle) / Math.Sin(angle));
                    break;
                default:
                    Console.WriteLine("Unkown Command");
                    break;
            }
        }
    }
}
