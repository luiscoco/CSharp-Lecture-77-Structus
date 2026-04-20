using System;

internal class Program
{
    private static void Main()
    {
        EmployeeMini firstEmployee = new EmployeeMini
        {
            Name = "Olivia",
            Department = "Finance"
        };

        EmployeeMini secondEmployee = new EmployeeMini
        {
            Name = "Ethan",
            Department = "IT"
        };

        EmployeeMini thirdEmployee = new EmployeeMini
        {
            Name = "Grace",
            Department = "Marketing"
        };

        // Overriding ToString gives us a clean description when we print the struct directly.
        Console.WriteLine(firstEmployee);
        Console.WriteLine(secondEmployee);
        Console.WriteLine(thirdEmployee);
    }
}

public struct EmployeeMini
{
    public string Name { get; set; }
    public string Department { get; set; }

    public override string ToString()
    {
        return $"{Name} works in the {Department} department.";
    }
}
