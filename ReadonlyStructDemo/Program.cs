using System;

internal class Program
{
    private static void Main()
    {
        ColorRgb red = new ColorRgb(255, 0, 0);
        ColorRgb green = new ColorRgb(0, 255, 0);
        ColorRgb blue = new ColorRgb(0, 0, 255);

        Console.WriteLine("RGB colors");
        red.PrintRgb();
        green.PrintRgb();
        blue.PrintRgb();
    }
}

// A readonly struct cannot change its data after it is created.
// This is useful when a value should stay the same and be safe from accidental changes.
public readonly struct ColorRgb
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }

    public ColorRgb(int red, int green, int blue)
    {
        Red = red;
        Green = green;
        Blue = blue;
    }

    public void PrintRgb()
    {
        Console.WriteLine($"RGB({Red}, {Green}, {Blue})");
    }
}
