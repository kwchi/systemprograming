namespace Lab1Task3
{
    class MyThread
    {
        public long Count = 0;
        public Thread Thrd;
        public static bool Stop = false;

        public MyThread(string name, ThreadPriority priority)
        {
            Thrd = new Thread(Run);
            Thrd.Name = name;
            Thrd.Priority = priority;
        }

        void Run()
        {
            while (!Stop && Count < 100000000)
            {
                Count++;
            }
            Stop = true;
        }
    }

// Варіант 2: Найвищий, Найнижчий, Вище середнього, Середній, Нижче середнього
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Запуск 5 потоків із різними пріоритетами...");

            MyThread mt1 = new MyThread("Найвищий", ThreadPriority.Highest);
            MyThread mt2 = new MyThread("Найнижчий", ThreadPriority.Lowest);
            MyThread mt3 = new MyThread("Вище середнього", ThreadPriority.AboveNormal);
            MyThread mt4 = new MyThread("Середній", ThreadPriority.Normal);
            MyThread mt5 = new MyThread("Нижче середнього", ThreadPriority.BelowNormal);

            MyThread[] threads = { mt1, mt2, mt3, mt4, mt5 };

            foreach (var t in threads) t.Thrd.Start();

            foreach (var t in threads) t.Thrd.Join();

            long totalIterations = 0;
            foreach (var t in threads) totalIterations += t.Count;

            Console.WriteLine("\nРезультати розподілу процесорного часу:");
            foreach (var t in threads)
            {
                double percent = (double)t.Count / totalIterations * 100;
                Console.WriteLine($"{t.Thrd.Name,-20} | {t.Count,10} ітерацій | {percent:F2}%");
            }
        }
    }
}