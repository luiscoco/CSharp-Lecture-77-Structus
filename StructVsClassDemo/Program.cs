using System;

internal class Program
{
    private static void Main()
    {
        // A struct variable stores its own copy of the data.
        BookStruct originalStructBook = new BookStruct { Title = "C# Basics" };
        BookStruct copiedStructBook = originalStructBook;
        copiedStructBook.Title = "Advanced C#";

        // A class variable stores a reference to an object.
        BookClass originalClassBook = new BookClass { Title = "C# Basics" };
        BookClass copiedClassBook = originalClassBook;
        copiedClassBook.Title = "Advanced C#";

        Console.WriteLine("Struct copy behavior");
        Console.WriteLine($"Original struct title: {originalStructBook.Title}");
        Console.WriteLine($"Copied struct title: {copiedStructBook.Title}");
        Console.WriteLine();

        Console.WriteLine("Class copy behavior");
        Console.WriteLine($"Original class title: {originalClassBook.Title}");
        Console.WriteLine($"Copied class title: {copiedClassBook.Title}");
    }
}

public struct BookStruct
{
    public string Title { get; set; }
}

public class BookClass
{
    public string Title { get; set; } = string.Empty;
}
