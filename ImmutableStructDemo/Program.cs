using System;

internal class Program
{
    private static void Main()
    {
        // Immutable data cannot be changed after it is created.
        // This can make code safer because values stay predictable.
        Money salary = new Money(2500.00m, "USD");
        Money bonus = new Money(450.50m, "USD");
        Money savings = new Money(9800.75m, "USD");

        Console.WriteLine("Money values");
        Console.WriteLine(salary);
        Console.WriteLine(bonus);
        Console.WriteLine(savings);
    }
}

public readonly struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public override string ToString()
    {
        return $"{Amount:0.00} {Currency}";
    }
}
