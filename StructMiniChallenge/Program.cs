using System;

internal class Program
{
    private static void Main()
    {
        // Create a few laptop values using the constructor.
        LaptopSpec[] laptops =
        {
            new LaptopSpec("Dell", "Inspiron 15", 16, 799.99m),
            new LaptopSpec("HP", "Pavilion", 8, 649.50m),
            new LaptopSpec("Lenovo", "ThinkPad E14", 32, 1099.00m)
        };

        Console.WriteLine("Laptop summaries");

        foreach (LaptopSpec laptop in laptops)
        {
            Console.WriteLine(laptop.GetSummary());
        }

        // Start by assuming the first laptop is the most expensive.
        LaptopSpec mostExpensiveLaptop = laptops[0];

        // Compare each laptop price to find the highest one.
        foreach (LaptopSpec laptop in laptops)
        {
            if (laptop.Price > mostExpensiveLaptop.Price)
            {
                mostExpensiveLaptop = laptop;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Most expensive laptop");
        Console.WriteLine(mostExpensiveLaptop.GetSummary());
    }
}

public struct LaptopSpec
{
    public string Brand { get; }
    public string Model { get; }
    public int RamGb { get; }
    public decimal Price { get; }

    public LaptopSpec(string brand, string model, int ramGb, decimal price)
    {
        Brand = brand;
        Model = model;
        RamGb = ramGb;
        Price = price;
    }

    public string GetSummary()
    {
        return $"{Brand} {Model} - RAM: {RamGb} GB - Price: {Price:C}";
    }
}
