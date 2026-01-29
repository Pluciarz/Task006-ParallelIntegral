using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using task006_parallelintegral.Models;
using task006_parallelintegral.Mathematic;

namespace task006_parallelintegral
{
    internal class Program
    {
        // TPL / ThreadPool (Parallel.For)
        private static double ComputeIntegral(IntegralModel integral)
        {
            double dx = integral.Resolution;
            double from = integral.From;
            double range = integral.To - integral.From;
            if (dx <= 0 || range <= 0) return 0.0;

            long steps = (long)Math.Ceiling(range / dx);
            double total = 0.0;

            if (integral.ParallelismDegree == 1)
            {
                for (long i = 0; i < steps; i++)
                {
                    double x = from + i * dx;
                    double x2 = x + dx;
                    double h = 0.5 * (integral.Integral(x) + integral.Integral(x2));
                    total += h * dx;
                }
                return total;
            }

            var po = new ParallelOptions();
            if (integral.ParallelismDegree > 0)
                po.MaxDegreeOfParallelism = integral.ParallelismDegree;

            object lockObj = new object();

            Parallel.For(0L, steps, po,
                () => 0.0,
                (i, state, localSum) =>
                {
                    double x = from + i * dx;
                    double x2 = x + dx;
                    double h = 0.5 * (integral.Integral(x) + integral.Integral(x2));
                    localSum += h * dx;
                    return localSum;
                },
                localSum =>
                {
                    lock (lockObj)
                    {
                        total += localSum;
                    }
                });

            return total;
        }

        // new Thread()
        private static double ComputeIntegralWithThreads(IntegralModel integral, int numberOfThreads)
        {
            double dx = integral.Resolution;
            double from = integral.From;
            double range = integral.To - integral.From;
            if (dx <= 0 || range <= 0) return 0.0;

            long steps = (long)Math.Ceiling(range / dx);
            if (steps == 0) return 0.0;

            int threadsCount = Math.Min(numberOfThreads, (int)steps);
            Thread[] threads = new Thread[threadsCount];
            double[] locals = new double[threadsCount];

            long baseChunk = steps / threadsCount;
            int remainder = (int)(steps % threadsCount);

            for (int t = 0; t < threadsCount; t++)
            {
                int localIndex = t;
                long startIndex = localIndex * baseChunk + Math.Min(localIndex, remainder);
                long count = baseChunk + (localIndex < remainder ? 1 : 0);

                threads[t] = new Thread(() =>
                {
                    double localSum = 0.0;
                    long endIndex = startIndex + count;
                    for (long i = startIndex; i < endIndex; i++)
                    {
                        double x = from + i * dx;
                        double x2 = x + dx;
                        double h = 0.5 * (integral.Integral(x) + integral.Integral(x2));
                        localSum += h * dx;
                    }
                    locals[localIndex] = localSum;
                })
                {
                    IsBackground = false
                };
            }

            for (int t = 0; t < threadsCount; t++) threads[t].Start();
            for (int t = 0; t < threadsCount; t++) threads[t].Join();

            double totalSum = 0.0;
            for (int t = 0; t < threadsCount; t++) totalSum += locals[t];

            return totalSum;
        }

        static void Main(string[] args)
        {
            int[] degrees = new int[] { 1, 2, 4, 8, Environment.ProcessorCount };

            var integrals = new (string name, IntegralModel model)[] 
            {
                ("NormalIntegral (3x^3 - 2x + 5) [0..10]", Integrals.NormalIntegral),
                ("NaturalIntegral (ln(x+1)) [0..20]", Integrals.NaturalIntegral),
                ("TrigonometricIntegral (sin·cos·sqrt(x)) [0..200000]", Integrals.TrigonometricIntegral)
            };

            foreach (var (name, model) in integrals)
            {
                Console.WriteLine();
                Console.WriteLine($"--- {name} ---");
                Console.WriteLine("st. rowno.\tmetoda\t\tczas ns\twartość przybliżona");
                foreach (var d in degrees)
                {
                    // TPL / ThreadPool (Parallel.For)
                    model.ParallelismDegree = d;
                    var sw = Stopwatch.StartNew();
                    double resultTpl = ComputeIntegral(model);
                    sw.Stop();
                    string degLabel = d.ToString();
                    TimeSpan ts = sw.Elapsed;
                    if (ts.TotalNanoseconds < 10000000 && d != 1)
                    {
                        Console.WriteLine($"{degLabel}\t\tTPL\t\t{ts.TotalNanoseconds}\t\t{Math.Round(resultTpl, 4)}");
                    }
                    else if (ts.TotalNanoseconds >= 10000000 && d != 1)
                    {
                        Console.WriteLine($"{degLabel}\t\tTPL\t\t{ts.TotalNanoseconds}\t{Math.Round(resultTpl, 4)}");
                    }
                    else if (ts.TotalNanoseconds < 10000000 && d == 1)
                    {
                        Console.WriteLine($"{degLabel}\t\tSek.\t\t{ts.TotalNanoseconds}\t\t{Math.Round(resultTpl, 4)}");
                    }
                    else
                    {
                        Console.WriteLine($"{degLabel}\t\tSek.\t\t{ts.TotalNanoseconds}\t{Math.Round(resultTpl, 4)}");
                    }
                    // new Thread()
                    if (d != 1)
                    {
                        var sw2 = Stopwatch.StartNew();
                        double resultThreads = ComputeIntegralWithThreads(model, d);
                        sw2.Stop();
                        TimeSpan ts2 = sw2.Elapsed;
                        if (ts2.TotalNanoseconds < 10000000)
                        {
                            Console.WriteLine($"{degLabel}\t\tnew Th.\t\t{ts2.TotalNanoseconds}\t\t{Math.Round(resultThreads, 4)}");
                        }
                        else
                        {
                            Console.WriteLine($"{degLabel}\t\tnew Th.\t\t{ts2.TotalNanoseconds}\t{Math.Round(resultThreads, 4)}");
                        }
                    }
                }
            }
        }
    }
}
