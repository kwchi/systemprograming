class Task1
{
    static void PrintNumbers()
    {
        for (int i = 1; i <= 40; i++)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");
            Thread.Sleep(200);
        }
    }

    static void PrintLetters()
    {
        for (char c = 'A'; c <= 'Z'; c++)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {c}");
            Thread.Sleep(300);
        }
    }

    public static void Main()
    {
        Thread t1 = new Thread(PrintNumbers);
        t1.Name = "NumberThread";
        
        Thread t2 = new Thread(PrintLetters);
        t2.Name = "LetterThread";

        t1.Start();
        t2.Start();
    }
}
