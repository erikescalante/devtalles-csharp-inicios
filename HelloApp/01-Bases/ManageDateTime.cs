namespace HelloApp;

public static partial class Program
{
    private static void ShowTime()
    {
        DateTime now = DateTime.Now;
        DateTime today = DateTime.Today;
        DateTime aWeekAgo = now.AddDays(-7);
        var customDate = new DateTime(2026, 12, 8);

        DayOfWeek weekDay = now.DayOfWeek;
        
        Console.WriteLine($"Fecha y hora actual: {now}");
        Console.WriteLine($"Fecha actual: {today.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Hace una semana la fecha era: {aWeekAgo.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Fecha personalizada: {customDate}");
        Console.WriteLine($"Día de la semana: {weekDay}");
    }
}