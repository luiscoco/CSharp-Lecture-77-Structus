using System;

internal class Program
{
    private static void Main()
    {
        // Structs can be useful for small pieces of related data like a product name and price.
        Product[] products =
        {
            new Product { Name = "Notebook", Price = 4.50m },
            new Product { Name = "Pen", Price = 1.20m },
            new Product { Name = "Backpack", Price = 24.99m },
            new Product { Name = "Water Bottle", Price = 12.75m }
        };

        decimal totalPrice = 0;

        Console.WriteLine("Product list");

        foreach (Product product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
            totalPrice += product.Price;
        }

        Console.WriteLine();
        Console.WriteLine($"Total price: {totalPrice:C}");
    }
}

public struct Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
