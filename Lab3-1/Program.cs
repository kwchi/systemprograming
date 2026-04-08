using System.Diagnostics;

namespace Task1_AllFormulas
{
    class Program
    {
        static void Main(string[] args)
        {
            int size = 10000000; 
            double[] dataSeq = new double[size];
            double[] dataPar = new double[size];
            Stopwatch sw = new Stopwatch();

            void ResetArrays()
            {
                for (int i = 0; i < size; i++) 
                { 
                    dataSeq[i] = i + 1.0; 
                    dataPar[i] = i + 1.0; 
                }
            }

            Console.WriteLine($"Розмір масиву: {size} елементів\n");

            //Формула 1: x = x / 10
            ResetArrays();
            Console.WriteLine("Формула 1: x = x / 10");
            
            sw.Restart();
            for (int i = 0; i < dataSeq.Length; i++) dataSeq[i] = dataSeq[i] / 10.0;
            sw.Stop();
            Console.WriteLine($"Послідовно: {sw.Elapsed.TotalSeconds:F4} с");

            sw.Restart();
            Parallel.For(0, dataPar.Length, i => { dataPar[i] = dataPar[i] / 10.0; });
            sw.Stop();
            Console.WriteLine($"Паралельно: {sw.Elapsed.TotalSeconds:F4} с\n");

            //Формула 2: x = x / pi
            ResetArrays();
            Console.WriteLine("Формула 2: x = x / pi");
            
            sw.Restart();
            for (int i = 0; i < dataSeq.Length; i++) dataSeq[i] = dataSeq[i] / Math.PI;
            sw.Stop();
            Console.WriteLine($"Послідовно: {sw.Elapsed.TotalSeconds:F4} с");

            sw.Restart();
            Parallel.For(0, dataPar.Length, i => { dataPar[i] = dataPar[i] / Math.PI; });
            sw.Stop();
            Console.WriteLine($"Паралельно: {sw.Elapsed.TotalSeconds:F4} с\n");

            //Формула 3: x = e^x / x^pi
            ResetArrays();
            Console.WriteLine("Формула 3: x = e^x / x^pi");
            
            sw.Restart();
            for (int i = 0; i < dataSeq.Length; i++) 
                dataSeq[i] = Math.Exp(dataSeq[i]) / Math.Pow(dataSeq[i], Math.PI);
            sw.Stop();
            Console.WriteLine($"Послідовно: {sw.Elapsed.TotalSeconds:F4} с");

            sw.Restart();
            Parallel.For(0, dataPar.Length, i => 
            { 
                dataPar[i] = Math.Exp(dataPar[i]) / Math.Pow(dataPar[i], Math.PI); 
            });
            sw.Stop();
            Console.WriteLine($"Паралельно: {sw.Elapsed.TotalSeconds:F4} с\n");

            //Формула 4: x = e^(pi * x) / x^pi
            ResetArrays();
            Console.WriteLine("Формула 4: x = e^(pi * x) / x^pi");
            
            sw.Restart();
            for (int i = 0; i < dataSeq.Length; i++) 
                dataSeq[i] = Math.Exp(Math.PI * dataSeq[i]) / Math.Pow(dataSeq[i], Math.PI);
            sw.Stop();
            Console.WriteLine($"Послідовно: {sw.Elapsed.TotalSeconds:F4} с");

            sw.Restart();
            Parallel.For(0, dataPar.Length, i => 
            { 
                dataPar[i] = Math.Exp(Math.PI * dataPar[i]) / Math.Pow(dataPar[i], Math.PI); 
            });
            sw.Stop();
            Console.WriteLine($"Паралельно: {sw.Elapsed.TotalSeconds:F4} с\n");

            Console.ReadLine();
        }
    }
}