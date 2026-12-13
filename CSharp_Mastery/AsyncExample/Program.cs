using AsyncExample;
using System.Diagnostics;

public class Program
{
    public static int[] GetRandomNumbers(int count, int min, int max)
    {
        Random random = new Random(DateTime.Now.Second);
        int[] numbers = new int[count];
        for (int i = 0; i < count; i++)
        {
            numbers[i] = random.Next(min, max);
        }
        return numbers;
    }

    public async static Task Main(string[] args)
    {
        var array1 = GetRandomNumbers(10000, 1, 10000);
        var array2 = GetRandomNumbers(10000, 10000, 20000);
        var array3 = GetRandomNumbers(10000, 20000, 30000);

        Console.WriteLine("Printing Original Array 1");
        foreach (var item in array1)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();
        Console.WriteLine("Printing Original Array 2");
        foreach (var item in array2)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();
        Console.WriteLine("Printing Original Array 3");
        foreach (var item in array3)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();

        BubbleSort<int> bubbleSort1 = new BubbleSort<int>(array1);
        BubbleSort<int> bubbleSort2 = new BubbleSort<int>(array2);
        BubbleSort<int> bubbleSort3 = new BubbleSort<int>(array3);

        var stopwatch = Stopwatch.StartNew();

        //Task[] tasks = new Task[3];

        //tasks[0] = bubbleSort1.Sort((x, y) => x > y);
        //tasks[1] = bubbleSort2.Sort((x, y) => x > y);
        //tasks[2] = bubbleSort3.Sort((x, y) => x > y);


        //await Task.WhenAll(tasks);

        await bubbleSort1.Sort((x, y) => x > y);
        await bubbleSort2.Sort((x, y) => x > y);
        await bubbleSort3.Sort((x, y) => x > y);


        stopwatch.Stop();

        Console.WriteLine("Printing Sorted Array 1");
        foreach (var item in bubbleSort1.Items)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();
        Console.WriteLine("Printing Sorted Array 2");
        foreach (var item in bubbleSort2.Items)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();
        Console.WriteLine("Printing Sorted Array 3");
        foreach (var item in bubbleSort3.Items)
        {
            Console.Write(item);
            Console.Write(", ");
        }
        Console.WriteLine();

        Console.WriteLine($"Time taken to sort the arrays: {stopwatch.ElapsedMilliseconds} ms");
    }
}

// 3764 ms vs 1324 ms
