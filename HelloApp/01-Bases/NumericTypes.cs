namespace HelloApp;

public static partial class Program
{
    private static void ShowNumericTypes()
    {
        int integerNumber = 42;
        double doubleNumber = 3.1416D;
        float floatNumber = 2.71F;
        long longNumber = 3_000_032_320L;
        decimal monetaryNumber = 99.99M;
        Console.WriteLine($"Integer: {integerNumber}");
        Console.WriteLine($"Double: {doubleNumber}");
        Console.WriteLine($"Float: {floatNumber}");
        Console.WriteLine($"Long: {longNumber}");
        Console.WriteLine($"Decimal: {monetaryNumber:C}");
    }
}