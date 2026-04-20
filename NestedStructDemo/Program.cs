using System;

internal class Program
{
    private static void Main()
    {
        // One struct can contain another struct as part of its data.
        EmployeeBadge firstBadge = new EmployeeBadge
        {
            EmployeeName = "Sofia",
            Id = 101,
            Address = new Address
            {
                City = "Madrid",
                Country = "Spain"
            }
        };

        EmployeeBadge secondBadge = new EmployeeBadge
        {
            EmployeeName = "Daniel",
            Id = 102,
            Address = new Address
            {
                City = "Lisbon",
                Country = "Portugal"
            }
        };

        Console.WriteLine("Employee badges");
        PrintBadge(firstBadge);
        Console.WriteLine();
        PrintBadge(secondBadge);
    }

    private static void PrintBadge(EmployeeBadge badge)
    {
        Console.WriteLine($"Name: {badge.EmployeeName}");
        Console.WriteLine($"ID: {badge.Id}");
        Console.WriteLine($"City: {badge.Address.City}");
        Console.WriteLine($"Country: {badge.Address.Country}");
    }
}

public struct Address
{
    public string City { get; set; }
    public string Country { get; set; }
}

public struct EmployeeBadge
{
    public string EmployeeName { get; set; }
    public int Id { get; set; }
    public Address Address { get; set; }
}
