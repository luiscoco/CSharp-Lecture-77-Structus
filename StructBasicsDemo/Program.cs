using System;

internal class Program
{
    private static void Main()
    {
        // A struct is a small data container that groups related values together.
        // Structs are value types, so each variable stores its own copy of the data.
        Point firstPoint = new Point();
        firstPoint.X = 10;
        firstPoint.Y = 20;

        Point secondPoint = new Point();
        secondPoint.X = -5;
        secondPoint.Y = 15;

        Console.WriteLine("Point values");
        Console.WriteLine($"First point: X = {firstPoint.X}, Y = {firstPoint.Y}");
        Console.WriteLine($"Second point: X = {secondPoint.X}, Y = {secondPoint.Y}");
    }
}

public struct Point
{
    public int X;
    public int Y;
}
