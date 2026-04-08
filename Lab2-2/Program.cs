class Task2
{
    static void CountToFive()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Task ID {Task.CurrentId}: count {i}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Task[] tasks = new Task[3];
        for (int i = 0; i < 3; i++)
        {
            tasks[i] = Task.Factory.StartNew(CountToFive);
            Console.WriteLine($"Created Task with ID: {tasks[i].Id}");
        }
        Task.WaitAll(tasks);
    }
}