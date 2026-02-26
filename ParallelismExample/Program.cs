using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Starting Parallelism Example");

        Parallel.Invoke(
            () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"Task1 - {i} - Thread {Thread.CurrentThread.ManagedThreadId}");
                }
            },
            () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"Task2 - {i} - Thread {Thread.CurrentThread.ManagedThreadId}");
                }
            }
        );

        Console.WriteLine("Finished");
    }
}