namespace Lab1
{
    class Program
    {
        static void PriorityWork()
        {
            for (int i = 0; i < 5; i++)
            {
                string name = Thread.CurrentThread.Name ?? "Без назви";
                Console.WriteLine(name + " працює... ітерація " + i);
                Thread.Sleep(500); 
            }
            Console.WriteLine(Thread.CurrentThread.Name + " завершено.");
        }

        static void BackgroundWork()
        {
            while (true) 
            {
                Console.WriteLine("фоновий потік працює...");
                Thread.Sleep(200);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("головний потік працює...");

            Thread t1 = new Thread(PriorityWork);
            t1.Name = "Пріоритетний-1";

            Thread t2 = new Thread(PriorityWork);
            t2.Name = "Пріоритетний-2";

            Thread bg = new Thread(BackgroundWork);
            bg.IsBackground = true; 

            t1.Start();
            t2.Start();
            bg.Start();
            t1.Join();
            t2.Join();

            Console.WriteLine("Завершено.");
        }
    }
}