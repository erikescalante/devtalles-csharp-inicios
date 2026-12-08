namespace HelloApp;

public static partial class Program
{
    private static void DaysOfLife()
    {
        var birthDate = new DateTime(2005, 5, 2);
        TimeSpan difference = DateTime.Now - birthDate;
        Console.WriteLine($"Has vivido {difference.Days} días.");
    }
}