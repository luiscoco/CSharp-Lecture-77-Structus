# Lecture 77: Structs Practice Projects

This folder contains 15 small C# console applications that teach structs step by step.
Each project focuses on one idea so beginners can learn the topic in small pieces.

## How to run a project

Open a terminal in this folder and run one of these commands:

```powershell
cd .\StructBasicsDemo
dotnet run
```

You can replace `StructBasicsDemo` with any of the other project folder names.

## Project list

1. `StructBasicsDemo`
2. `StructWithPropertiesDemo`
3. `StructConstructorDemo`
4. `StructMethodsDemo`
5. `StructVsClassDemo`
6. `PassStructToMethodDemo`
7. `StructArrayDemo`
8. `ReadonlyStructDemo`
9. `ImmutableStructDemo`
10. `CarPositionStructDemo`
11. `StructDefaultValuesDemo`
12. `NestedStructDemo`
13. `StructListDemo`
14. `StructToStringDemo`
15. `StructMiniChallenge`

## 1. StructBasicsDemo

File: [StructBasicsDemo/Program.cs](StructBasicsDemo/Program.cs)

This project introduces the simplest possible struct.
It shows that a struct can store related values together.

```csharp
public struct Point
{
    public int X;
    public int Y;
}
```

Explanation:
- `Point` is a struct that groups two coordinates.
- `X` and `Y` are public fields, so they can be assigned directly.
- This is useful for simple data like positions.

```csharp
Point firstPoint = new Point();
firstPoint.X = 10;
firstPoint.Y = 20;
```

Explanation:
- A variable of type `Point` is created.
- Values are assigned one by one.
- Because a struct is a value type, the variable stores the data itself.

## 2. StructWithPropertiesDemo

File: [StructWithPropertiesDemo/Program.cs](StructWithPropertiesDemo/Program.cs)

This project shows that structs can contain properties and methods, not only fields.

```csharp
public struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int GetArea()
    {
        return Width * Height;
    }
}
```

Explanation:
- `Width` and `Height` are auto-properties.
- `GetArea()` uses the struct's own data to calculate a result.
- This helps students see that structs can hold both data and behavior.

## 3. StructConstructorDemo

File: [StructConstructorDemo/Program.cs](StructConstructorDemo/Program.cs)

This project teaches how to initialize a struct with a constructor.

```csharp
public struct StudentGrade
{
    public string StudentName { get; set; }
    public int Grade { get; set; }

    public StudentGrade(string studentName, int grade)
    {
        StudentName = studentName;
        Grade = grade;
    }
}
```

Explanation:
- The constructor receives the values needed to build the struct.
- The properties are assigned inside the constructor body.
- This makes object creation cleaner and more organized.

```csharp
StudentGrade firstStudent = new StudentGrade("Ava", 92);
```

Explanation:
- The constructor is called at creation time.
- The new value starts with meaningful data immediately.

## 4. StructMethodsDemo

File: [StructMethodsDemo/Program.cs](StructMethodsDemo/Program.cs)

This project focuses on behavior inside a struct.

```csharp
public struct Temperature
{
    public double Celsius { get; set; }

    public double ToFahrenheit()
    {
        return (Celsius * 9 / 5) + 32;
    }
}
```

Explanation:
- `Celsius` stores the temperature.
- `ToFahrenheit()` performs a conversion using the stored value.
- This is a good example of encapsulation: data and related logic stay together.

## 5. StructVsClassDemo

File: [StructVsClassDemo/Program.cs](StructVsClassDemo/Program.cs)

This project compares struct behavior with class behavior.

```csharp
BookStruct originalStructBook = new BookStruct { Title = "C# Basics" };
BookStruct copiedStructBook = originalStructBook;
copiedStructBook.Title = "Advanced C#";
```

Explanation:
- `copiedStructBook` gets a copy of the original struct value.
- Changing the copy does not change `originalStructBook`.
- This demonstrates value type behavior.

```csharp
BookClass originalClassBook = new BookClass { Title = "C# Basics" };
BookClass copiedClassBook = originalClassBook;
copiedClassBook.Title = "Advanced C#";
```

Explanation:
- Both class variables refer to the same object.
- Changing one reference affects the same underlying object.
- This demonstrates reference type behavior.

## 6. PassStructToMethodDemo

File: [PassStructToMethodDemo/Program.cs](PassStructToMethodDemo/Program.cs)

This project shows what happens when a struct is passed to a method.

```csharp
private static void IncrementNormally(Counter counter)
{
    counter.Value++;
}
```

Explanation:
- The method receives a copy of the struct.
- The copied value changes inside the method.
- The original value in `Main` stays the same.

```csharp
private static void IncrementWithRef(ref Counter counter)
{
    counter.Value++;
}
```

Explanation:
- `ref` passes the original variable, not a copy.
- The change is applied to the original struct.
- This is an important lesson about value-copy behavior.

## 7. StructArrayDemo

File: [StructArrayDemo/Program.cs](StructArrayDemo/Program.cs)

This project stores several structs in an array.

```csharp
Product[] products =
{
    new Product { Name = "Notebook", Price = 4.50m },
    new Product { Name = "Pen", Price = 1.20m },
    new Product { Name = "Backpack", Price = 24.99m },
    new Product { Name = "Water Bottle", Price = 12.75m }
};
```

Explanation:
- Each item in the array is a `Product` struct.
- A struct works well for small related values like a product name and price.
- The example also teaches loops and totals.

```csharp
foreach (Product product in products)
{
    totalPrice += product.Price;
}
```

Explanation:
- The loop visits every product in the array.
- The prices are added together to calculate a total.

## 8. ReadonlyStructDemo

File: [ReadonlyStructDemo/Program.cs](ReadonlyStructDemo/Program.cs)

This project introduces `readonly struct`.

```csharp
public readonly struct ColorRgb
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }
}
```

Explanation:
- `readonly struct` means the value should not change after creation.
- The properties only have getters.
- This is useful when values should stay fixed and predictable.

```csharp
public ColorRgb(int red, int green, int blue)
{
    Red = red;
    Green = green;
    Blue = blue;
}
```

Explanation:
- The constructor gives each color its starting values.
- After that, the instance cannot be modified.

## 9. ImmutableStructDemo

File: [ImmutableStructDemo/Program.cs](ImmutableStructDemo/Program.cs)

This project reinforces the idea of immutability.

```csharp
public readonly struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
}
```

Explanation:
- `Money` is created with an amount and a currency.
- There are no setters, so the data cannot be changed later.
- Immutable values are often safer because they reduce accidental changes.

```csharp
public override string ToString()
{
    return $"{Amount:0.00} {Currency}";
}
```

Explanation:
- `ToString()` gives a clean output format for display.
- This makes console output easier to read.

## 10. CarPositionStructDemo

File: [CarPositionStructDemo/Program.cs](CarPositionStructDemo/Program.cs)

This project uses a struct to model a real-world concept.

```csharp
public struct CarPosition
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Speed { get; set; }
}
```

Explanation:
- The struct stores related information about a moving car.
- This is a practical example of a small data container.
- It helps students connect structs to real applications.

```csharp
public void DisplayPosition()
{
    Console.WriteLine(
        $"Latitude: {Latitude:F4}, Longitude: {Longitude:F4}, Speed: {Speed:F1} km/h");
}
```

Explanation:
- The method formats the data in a clear way.
- This shows that a struct can include helper behavior.

## 11. StructDefaultValuesDemo

File: [StructDefaultValuesDemo/Program.cs](StructDefaultValuesDemo/Program.cs)

This project teaches default values in structs.

```csharp
OrderInfo defaultOrder = default;
```

Explanation:
- `default` creates a struct with all members set to their default values.
- `int` becomes `0`.
- `decimal` becomes `0`.
- `string` becomes `null`.

```csharp
Console.WriteLine($"Customer Name: {order.CustomerName ?? "null"}");
```

Explanation:
- The null-coalescing operator `??` prints `"null"` when the string is missing.
- This makes the default behavior easy to see on screen.

## 12. NestedStructDemo

File: [NestedStructDemo/Program.cs](NestedStructDemo/Program.cs)

This project shows that one struct can contain another struct.

```csharp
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
```

Explanation:
- `EmployeeBadge` includes an `Address` property.
- That means one struct is nested inside another.
- This is useful when data naturally belongs together.

## 13. StructListDemo

File: [StructListDemo/Program.cs](StructListDemo/Program.cs)

This project stores structs in a generic collection.

```csharp
List<TaskItem> tasks = new List<TaskItem>
{
    new TaskItem { Title = "Read Chapter 1", IsCompleted = true },
    new TaskItem { Title = "Practice structs", IsCompleted = true },
    new TaskItem { Title = "Write notes", IsCompleted = false },
    new TaskItem { Title = "Review homework", IsCompleted = false }
};
```

Explanation:
- `List<TaskItem>` stores multiple struct values.
- This shows that structs work well with generic collections.
- The example is simple but useful for learning.

```csharp
if (task.IsCompleted)
{
    completedCount++;
}
```

Explanation:
- The code checks each task.
- The counter increases only for completed tasks.

## 14. StructToStringDemo

File: [StructToStringDemo/Program.cs](StructToStringDemo/Program.cs)

This project teaches why overriding `ToString()` is helpful.

```csharp
public override string ToString()
{
    return $"{Name} works in the {Department} department.";
}
```

Explanation:
- `ToString()` controls what appears when the struct is printed.
- This avoids messy default output.
- It makes the program easier to read.

```csharp
Console.WriteLine(firstEmployee);
```

Explanation:
- The struct is printed directly.
- C# automatically calls `ToString()`.

## 15. StructMiniChallenge

File: [StructMiniChallenge/Program.cs](StructMiniChallenge/Program.cs)

This project combines several struct ideas into one mini challenge.

```csharp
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
}
```

Explanation:
- The struct stores four related values.
- A constructor is used to initialize them.
- Getter-only properties help keep the example organized.

```csharp
foreach (LaptopSpec laptop in laptops)
{
    if (laptop.Price > mostExpensiveLaptop.Price)
    {
        mostExpensiveLaptop = laptop;
    }
}
```

Explanation:
- The loop checks each laptop price.
- The highest-priced laptop is kept in `mostExpensiveLaptop`.
- This adds a simple problem-solving task to the project.

## Summary

These projects teach the main beginner-level struct ideas:

- Basic struct creation
- Fields and properties
- Methods inside structs
- Constructors
- Value type behavior
- Passing structs to methods
- Arrays and lists of structs
- Readonly and immutable structs
- Nested structs
- Overriding `ToString()`
- Simple real-world modeling

All projects compile successfully and are ready to run individually.
