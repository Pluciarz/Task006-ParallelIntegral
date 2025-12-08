using System;
using System.Collections.Generic;
using System.Text;
using task006_parallelintegral.Models;

namespace task006_parallelintegral.Mathematic
{
    internal class Integrals
    {
        public static IntegralModel NormalIntegral { get; } = new IntegralModel
        {
            From = 0,
            To = 10,
            Resolution = 0.01,
            Integral = NormalIntegralFunc
        };

        public static IntegralModel NaturalIntegral { get; } = new IntegralModel
        {
            From = 0,
            To = 20,
            Resolution = 0.01,
            Integral = NaturalIntegralFunc
        };

        public static IntegralModel TrigonometricIntegral { get; } = new IntegralModel
        {
            From = 0,
            To = 200000,
            Resolution = 0.01,
            Integral = TrigonometricIntegralFunc
        };

        public static double NormalIntegralFunc(double x)
        {
            return 3 * Math.Pow(x, 3) - 2 * x + 5;
        }

        public static double NaturalIntegralFunc(double x)
        {
            return Math.Log(x + 1);
        }

        public static double TrigonometricIntegralFunc(double x)
        {
            return Math.Sin(x) * Math.Cos(x) * Math.Sqrt(x);
        }
    }
}
