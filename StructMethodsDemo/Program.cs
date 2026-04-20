using System;

internal class Program
{
    private static void Main()
    {
        Temperature[] temperatures =
        {
            new Temperature { Celsius = 0 },
            new Temperature { Celsius = 22.5 },
            new Temperature { Celsius = 37 }
        };

        // A struct can encapsulate behavior, which means it can perform actions with its own data.
        Console.WriteLine("Temperature conversion");

        foreach (Temperature temperature in temperatures)
        {
            Console.WriteLine(
                $"{temperature.Celsius:F1} C = {temperature.ToFahrenheit():F1} F");
        }
    }
}

public struct Temperature
{
    public double Celsius { get; set; }

    public double ToFahrenheit()
    {
        return (Celsius * 9 / 5) + 32;
    }
}
