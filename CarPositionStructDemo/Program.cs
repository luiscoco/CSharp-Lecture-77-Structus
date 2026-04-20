using System;

internal class Program
{
    private static void Main()
    {
        // A struct is a good fit here because a car position is a small group of related values.
        CarPosition[] positions =
        {
            new CarPosition { Latitude = 40.4168, Longitude = -3.7038, Speed = 52.5 },
            new CarPosition { Latitude = 41.3874, Longitude = 2.1686, Speed = 61.2 },
            new CarPosition { Latitude = 39.4699, Longitude = -0.3763, Speed = 48.0 }
        };

        Console.WriteLine("Car positions");

        foreach (CarPosition position in positions)
        {
            position.DisplayPosition();
        }
    }
}

public struct CarPosition
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Speed { get; set; }

    public void DisplayPosition()
    {
        Console.WriteLine(
            $"Latitude: {Latitude:F4}, Longitude: {Longitude:F4}, Speed: {Speed:F1} km/h");
    }
}
