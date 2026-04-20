using System;

internal class Program
{
    private static void Main()
    {
        Counter normalCounter = new Counter { Value = 5 };

        Console.WriteLine("Passing a struct normally");
        Console.WriteLine($"Before method call: {normalCounter.Value}");
        IncrementNormally(normalCounter);
        Console.WriteLine($"After method call: {normalCounter.Value}");
        Console.WriteLine();

        Counter refCounter = new Counter { Value = 5 };

        Console.WriteLine("Passing a struct with ref");
        Console.WriteLine($"Before method call: {refCounter.Value}");
        IncrementWithRef(ref refCounter);
        Console.WriteLine($"After method call: {refCounter.Value}");
    }

    // This method receives a copy, so the original value in Main does not change.
    private static void IncrementNormally(Counter counter)
    {
        counter.Value++;
        Console.WriteLine($"Inside method: {counter.Value}");
    }

    // The ref keyword passes the original variable, so changes are kept.
    private static void IncrementWithRef(ref Counter counter)
    {
        counter.Value++;
        Console.WriteLine($"Inside method: {counter.Value}");
    }
}

public struct Counter
{
    public int Value { get; set; }
}
