using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Task2_ModifiedTask1_AllFormulas
{
    class Program
    {
        static void Main(string[] args)
        {
            int size = 10000000; 
            double[] dataPar = new double[size];
            Stopwatch sw = new Stopwatch();

            const double TARGET_VALUE = 500000.0;
            const double EPSILON = 0.5;

            void ResetArray()
            {
                for (int i = 0; i < size; i++) 
                { 
                    dataPar[i] = i + 1.0; 
                }
            }

            Console.WriteLine($"Розмір масиву: {size} елементів");
            Console.WriteLine($"Шукаємо значення {TARGET_VALUE} з відхиленням {EPSILON}\n");

            // --- Формула 1: x = x / 10 ---
            ResetArray();
            Console.WriteLine("Формула 1: x = x / 10");
            sw.Restart();
            ParallelLoopResult res1 = Parallel.For(0, dataPar.Length, (i, pls) => 
            { 
                dataPar[i] = dataPar[i] / 10.0; 
                if (Math.Abs(dataPar[i] - TARGET_VALUE) <= EPSILON)
                {
                    pls.Break();
                }
            });
            sw.Stop();
            PrintResult(res1, sw.Elapsed.TotalSeconds);

            // --- Формула 2: x = x / pi ---
            ResetArray();
            Console.WriteLine("Формула 2: x = x / pi");
            sw.Restart();
            ParallelLoopResult res2 = Parallel.For(0, dataPar.Length, (i, pls) => 
            { 
                dataPar[i] = dataPar[i] / Math.PI; 
                if (Math.Abs(dataPar[i] - TARGET_VALUE) <= EPSILON)
                {
                    pls.Break();
                }
            });
            sw.Stop();
            PrintResult(res2, sw.Elapsed.TotalSeconds);

            // --- Формула 3: x = e^x / x^pi ---
            ResetArray();
            Console.WriteLine("Формула 3: x = e^x / x^pi");
            sw.Restart();
            ParallelLoopResult res3 = Parallel.For(0, dataPar.Length, (i, pls) => 
            { 
                dataPar[i] = Math.Exp(dataPar[i]) / Math.Pow(dataPar[i], Math.PI); 
                if (Math.Abs(dataPar[i] - TARGET_VALUE) <= EPSILON)
                {
                    pls.Break();
                }
            });
            sw.Stop();
            PrintResult(res3, sw.Elapsed.TotalSeconds);

            // --- Формула 4: x = e^(pi * x) / x^pi ---
            ResetArray();
            Console.WriteLine("Формула 4: x = e^(pi * x) / x^pi");
            sw.Restart();
            ParallelLoopResult res4 = Parallel.For(0, dataPar.Length, (i, pls) => 
            { 
                dataPar[i] = Math.Exp(Math.PI * dataPar[i]) / Math.Pow(dataPar[i], Math.PI); 
                if (Math.Abs(dataPar[i] - TARGET_VALUE) <= EPSILON)
                {
                    pls.Break();
                }
            });
            sw.Stop();
            PrintResult(res4, sw.Elapsed.TotalSeconds);

            Console.ReadLine();
        }

        static void PrintResult(ParallelLoopResult res, double seconds)
        {
            if (!res.IsCompleted && res.LowestBreakIteration.HasValue)
                Console.WriteLine($"Перервано на індексі: {res.LowestBreakIteration}. Час: {seconds:F4} с\n");
            else
                Console.WriteLine($"Завершено без переривання (значення не знайдено). Час: {seconds:F4} с\n");
        }
    }
}