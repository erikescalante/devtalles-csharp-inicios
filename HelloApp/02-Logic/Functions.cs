namespace HelloApp;

public static partial class Program
{
    private static double CalculateArea(double width, double height) => width * height;

    private static string EvaluateNumber(int number)
    {
        return number switch
        {
            > 0 => "positivo",
            < 0 => "negativo",
            _ => "cero"
        };
    }
    
    private static void Functions()
    {
        double area = CalculateArea(4.5, 2.3);
        WriteLine($"El area es: {area}");

        string evaluated = EvaluateNumber(-45);
        WriteLine($"El número evaluado es {evaluated}");
    }
}