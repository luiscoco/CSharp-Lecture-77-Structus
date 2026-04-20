using System;

internal class Program
{
    private static void Main()
    {
        // Structs can contain properties and methods, not only fields.
        Rectangle rectangle = new Rectangle
        {
            Width = 8,
            Height = 5
        };

        Console.WriteLine("Rectangle details");
        Console.WriteLine($"Width: {rectangle.Width}");
        Console.WriteLine($"Height: {rectangle.Height}");
        Console.WriteLine($"Area: {rectangle.GetArea()}");
    }
}

public struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }

    // This method uses the struct's data to calculate the area.
    public int GetArea()
    {
        return Width * Height;
    }
}
