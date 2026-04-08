class Task1
{
    static void PrintNumbers()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"Number: {i}");
            Thread.Sleep(200);
        }
    }

    static void PrintLetters()
    {
        for (char c = 'A'; c <= 'J'; c++)
        {
            Console.WriteLine($"Letter: {c}");
            Thread.Sleep(200);
        }
    }

    static void Main()
    {
        Task t1 = new Task(PrintNumbers);
        Task t2 = new Task(PrintLetters);

        t1.Start();
        t2.Start();

        Task.WaitAll(t1, t2);
        Console.WriteLine("Task 1&2 completed.");
    }
}