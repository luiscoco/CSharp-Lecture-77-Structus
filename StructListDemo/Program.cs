using System;
using System.Collections.Generic;

internal class Program
{
    private static void Main()
    {
        // Structs can be stored in generic collections such as List<T>.
        List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Title = "Read Chapter 1", IsCompleted = true },
            new TaskItem { Title = "Practice structs", IsCompleted = true },
            new TaskItem { Title = "Write notes", IsCompleted = false },
            new TaskItem { Title = "Review homework", IsCompleted = false }
        };

        int completedCount = 0;

        Console.WriteLine("Task list");

        foreach (TaskItem task in tasks)
        {
            Console.WriteLine($"{task.Title} - Completed: {task.IsCompleted}");

            if (task.IsCompleted)
            {
                completedCount++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Completed tasks: {completedCount}");
    }
}

public struct TaskItem
{
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}
