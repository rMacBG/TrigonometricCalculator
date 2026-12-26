using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Trigonometric_functions_claculator.Core;

namespace TrigonometricFunctionsCalculator.Core
{
    public class Calculations
    {
        public static void TrigonometricCalculations()
        {
            while (true)
            {

                string[]? parts = Console.ReadLine()
                    .ToLower()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0)
                {
                    continue;
                }

                if (parts[0] == "stop")
                {
                    break;
                }

                if (parts[0] == "graph")
                {
                    if (parts.Length is < 2 or > 3)
                    {
                        Console.WriteLine("Use: graph [type] or graph [type] [degrees].");
                        continue;
                    }

                    double? highlightDeg = null;
                    if (parts.Length == 3)
                    {
                        if (!double.TryParse(parts[2], out double parsedDeg))
                        {
                            Console.WriteLine("Degrees must be a valid number.");
                            continue;
                        }
                        highlightDeg = parsedDeg;
                    }

                    try
                    {
                        double minDeg = highlightDeg is double d ? Math.Min(-180, d - 90) : -180;
                        double maxDeg = highlightDeg is double d2 ? Math.Max(360, d2 + 90) : 360;

                        var samples = GraphSampler.Sample(parts[1], minDeg, maxDeg);
                        ConsoleGraphRenderer.Draw(samples, highlightDeg: highlightDeg);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    continue;
                }
                if (parts.Length != 2)
                {
                    Console.WriteLine("Type angle [type] and angle [degrees].");
                    continue;
                }
                double angle = double.Parse(parts[1]);
                angle = angle * Math.PI / 180;

                switch (parts[0])
                {

                    case "sin":
                        Console.WriteLine($"The degrees in radians in sinus are {SinCalculation(angle):f2}");
                        break;
                    case "cos":
                        Console.WriteLine($"The degrees in radians in cosinus are {CosCalculation(angle):f2}");

                        break;
                    case "tan":
                        Console.WriteLine($"The degrees in radians in tanget are {TanCalculation(angle):f2}");

                        break;
                    case "cotan":
                        Console.WriteLine($"The degrees in radians in cotangent are {CotangCalculation(angle):f2}");

                        break;
                    default:
                        Console.WriteLine("Unkown Command");
                        break;
                }

            }
        }

        public static double SinCalculation(double angle)
        {
            double result = Math.Sin(angle);

            return result;
        }

        public static double CosCalculation(double angle)
        {
            double result = Math.Cos(angle);

            return result;
        }

        public static double TanCalculation(double angle)
        {
            double result = Math.Tan(angle);

            return result;
        }

        public static double CotangCalculation(double angle)
        {
            double result = Math.Cos(angle) / Math.Sin(angle);

            return result;
        }
    }
}
