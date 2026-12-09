namespace HelloApp;

public static partial class Program
{
    private static void Conversions()
    {
        // Conversiones implícitas
        int number = 42;
        double decimalNumber = number;
        WriteLine(decimalNumber);
        
        // Conversiones explícitas
        double dNumber = 45.5;
        int intNumber = (int)dNumber;
        WriteLine(intNumber);
        
        // Convert y parse
        
        // parse
        string text = "123";
        int parsedNumber = int.Parse(text);
        WriteLine(parsedNumber);
        
        // convert
        double anotherDNumber = 50.8;
        int convertedNumber = Convert.ToInt32(anotherDNumber); //Redondear
        WriteLine(convertedNumber);
        
        // Casteo
        int castedNumber = (int)anotherDNumber;
        WriteLine(castedNumber); // Truncar
    }
}