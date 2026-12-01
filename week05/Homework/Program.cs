using System;
namespace Homework
{
class Program
{
    static void Main(string[] args)
    {
        Assignment assign = new Assignment("George Ekpo", "Multiplication");
        Console.WriteLine($"{assign.GetSummary()}");
        Console.WriteLine();
        Console.WriteLine("--------------------------");
        Console.WriteLine();
        MathAssignment math = new MathAssignment("Joshua Ekpo", "Fractions", "7.3", "8-19");
        Console.WriteLine($"{math.GetSummary()}");
        Console.WriteLine($"{math.GetHomeworkList()}");
        Console.WriteLine();
        Console.WriteLine("--------------------------");
        Console.WriteLine();
        WritingAssignment write = new WritingAssignment("Favour Ekpo", "History", "Nigeria Leaders and their Story");
        Console.WriteLine($"{write.GetSummary()}");
        Console.WriteLine($"{write.GetWritingInformation()}");

    }
}
}