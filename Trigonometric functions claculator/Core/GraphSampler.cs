using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrigonometricFunctionsCalculator.Core;

namespace Trigonometric_functions_claculator.Core
{
    public readonly record struct GraphSample(double degrees, double? Value, bool isAsymptote);
    public static class GraphSampler
    {
        private const double Eps = 1e-12;

        public static List<GraphSample> Sample(string function, double minDeg = -180, double MaxDeg = 360, double stepDeg = 15)
        {
            var samples = new List<GraphSample>();

            for(double deg = minDeg; deg <= MaxDeg + Eps; deg += stepDeg)
            {
                double radians = deg * Math.PI / 180;

                switch (function)
                {
                    case "sin":
                        samples.Add(new GraphSample(deg, Calculations.SinCalculation(radians), false));
                        break;
                    case "cos":
                        samples.Add(new GraphSample(deg, Calculations.CosCalculation(radians), false));
                        break;
                    case "tan":
                        bool TanAsymptote = Math.Abs(Calculations.CosCalculation(radians)) <= Eps;
                        samples.Add(new GraphSample(deg,TanAsymptote ? null : Calculations.TanCalculation(radians), TanAsymptote));
                        break;
                    case "cotan":
                        bool CotanAsymptote = Math.Abs(Calculations.SinCalculation(radians)) <= Eps;

                        samples.Add(new GraphSample(deg, CotanAsymptote ? null : Calculations.CotangCalculation(radians), CotanAsymptote));
                        break;
                    default:
                        throw new ArgumentException($"Unknown function: {function}");
                            
                }
            }

            return samples;
        }
    }
}
