using System;

internal class Program
{
    private static void Main()
    {
        // A constructor lets us set up the struct with values at the moment we create it.
        StudentGrade firstStudent = new StudentGrade("Ava", 92);
        StudentGrade secondStudent = new StudentGrade("Liam", 85);
        StudentGrade thirdStudent = new StudentGrade("Noah", 78);

        Console.WriteLine("Student grades");
        PrintStudent(firstStudent);
        PrintStudent(secondStudent);
        PrintStudent(thirdStudent);
    }

    private static void PrintStudent(StudentGrade student)
    {
        Console.WriteLine($"Student: {student.StudentName}, Grade: {student.Grade}");
    }
}

public struct StudentGrade
{
    public string StudentName { get; set; }
    public int Grade { get; set; }

    // In a struct constructor, we assign every property we want to initialize.
    public StudentGrade(string studentName, int grade)
    {
        StudentName = studentName;
        Grade = grade;
    }
}
