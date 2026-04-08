class Task3
{
    static void Main()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine());

        Task<int> sumTask = Task.Run(() => {
            int sum = 0;
            for (int i = 1; i <= n; i++) sum += i;
            return sum;
        });

        Task displayTask = sumTask.ContinueWith(prevTask => {
            Console.WriteLine($"The sum is: {prevTask.Result}");
        });

        displayTask.Wait();
    }
}