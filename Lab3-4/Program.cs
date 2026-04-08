using System.Diagnostics;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            int size = 10000000;
            double[] data = new double[size];

            for (int i = 0; i < size; i++) 
            { 
                data[i] = (i + 1.0) / 10.0; 
            }

            const double TARGET_VALUE = 500000.0;
            const double EPSILON = 0.1;

            Console.WriteLine($"Шукаємо значення {TARGET_VALUE} з відхиленням {EPSILON} через ForEach (лямбда-вираз)...");

            Stopwatch sw = new Stopwatch();
            sw.Start();

            ParallelLoopResult loopResult = Parallel.ForEach(data, (val, pls) =>
            {
                if (Math.Abs(val - TARGET_VALUE) <= EPSILON)
                {
                    Console.WriteLine($"Знайдено значення {val}.");
                    pls.Break();
                }
            });

            sw.Stop();

            if (!loopResult.IsCompleted)
            {
                Console.WriteLine("\nЦикл ForEach достроково перервано.");
            }
            else
            {
                Console.WriteLine("\nЦикл завершився повністю.");
            }

            Console.WriteLine($"Час роботи ForEach: {sw.Elapsed.TotalSeconds:F4} с");
            Console.ReadLine();
        }
    }
}