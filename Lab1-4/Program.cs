namespace Lab1Task4
{
    class MyThread
    {
        public long Count = 0;
        public Thread Thrd;
        public ThreadPriority SavedPriority;
        public static bool GlobalStop = false;

        public MyThread(string name, ThreadPriority priority)
        {
            Thrd = new Thread(Run);
            Thrd.Name = name;
            Thrd.Priority = priority;
            SavedPriority = priority;
        }

        void Run()
        {
            while (!GlobalStop)
            {
                Count++;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Аналізатор розподілу часу ЦП");

            Console.Write("Введіть кількість потоків: ");
            if (!int.TryParse(Console.ReadLine(), out int threadCount)) return;

            List<MyThread> threads = new List<MyThread>();

            for (int i = 0; i < threadCount; i++)
            {
                Console.WriteLine("\nНалаштування потоку #" + (i + 1));
                Console.Write("Назва: ");
                string name = Console.ReadLine() ?? "UnknownThread";

                Console.WriteLine("Пріоритет (0-Lowest, 1-BelowNormal, 2-Normal, 3-AboveNormal, 4-Highest):");
                if (int.TryParse(Console.ReadLine(), out int p))
                {
                    threads.Add(new MyThread(name, (ThreadPriority)p));
                }
            }

            MyThread.GlobalStop = false;

            Console.WriteLine("\nЗапуск потоків на 5 секунд для вимірювання...");
            foreach (var t in threads) t.Thrd.Start();

            for (int i = 0; i < 10; i++) 
            {
                Console.Clear(); 
                foreach (var t in threads)
                {
                    Console.WriteLine($"{t.Thrd.Name,-15} | Стан: {t.Thrd.ThreadState,-15} | Лічильник: {t.Count}");
                }
                Thread.Sleep(500);
            }
            MyThread.GlobalStop = true;

            foreach (var t in threads) t.Thrd.Join();

            long totalIterations = 0;
            foreach (var t in threads) totalIterations += t.Count;

            Console.WriteLine("\n" + new string('-', 70));
            Console.WriteLine("{0,-15} | {1,-18} | {2,-15} | {3,-10}", "Назва", "Пріоритет", "Ітерації", "Доля %");
            Console.WriteLine(new string('-', 70));

            foreach (var t in threads)
            {
                double percent = (totalIterations > 0) ? (double)t.Count / totalIterations * 100 : 0;
                Console.WriteLine("{0,-15} | {1,-18} | {2,-15} | {3,-10:F2}%", 
                    t.Thrd.Name, t.SavedPriority, t.Count, percent);
            }
            Console.WriteLine(new string('-', 70));
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}