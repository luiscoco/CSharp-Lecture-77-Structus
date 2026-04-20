using System;

internal class Program
{
    private static void Main()
    {
        // When a struct is created with default, numeric values become 0
        // and reference values such as strings become null.
        OrderInfo defaultOrder = default;

        OrderInfo customOrder = new OrderInfo
        {
            OrderId = 1001,
            CustomerName = "Maria Lopez",
            Total = 249.99m
        };

        Console.WriteLine("Default order");
        PrintOrder(defaultOrder);
        Console.WriteLine();

        Console.WriteLine("Initialized order");
        PrintOrder(customOrder);
    }

    private static void PrintOrder(OrderInfo order)
    {
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Customer Name: {order.CustomerName ?? "null"}");
        Console.WriteLine($"Total: {order.Total:C}");
    }
}

public struct OrderInfo
{
    public int OrderId { get; set; }
    public string? CustomerName { get; set; }
    public decimal Total { get; set; }
}
