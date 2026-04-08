using System.Numerics;

namespace Invoke_Par
{
    class Program
    {
        static void CalculateFactorial(int n)
        {
            BigInteger fact = 1;
            for (int i = 1; i <= n; i++) fact *= i;
            Console.WriteLine($"Method 1 (Factorial of {n}): {fact}");
        }

        static void CalculateSum(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++) sum += i;
            Console.WriteLine($"Method 2 (Sum 1 to {n}): {sum}");
        }

        static void ShowMessage()
        {
            Console.WriteLine("Method 3: Task started...");
            Thread.Sleep(300);
            Console.WriteLine("Method 3: Done after 300ms delay.");
        }

        static void Main(string[] args)
        {

            Console.Write("Enter a number (n) for calculations: ");
            if (!int.TryParse(Console.ReadLine(), out int n))
            {
                n = 5;
                Console.WriteLine("Invalid input. Using default n = 5.");
            }

            Parallel.Invoke(
                () => CalculateFactorial(n),
                () => CalculateSum(n),
                () => ShowMessage()
            );

            Console.ReadLine();
        }
    }
}