namespace HelloApp;

public static partial class Program
{
    private static void ShowStringType()
    {
        const string nombre = "Juan";
        const string message = "Hola! " + nombre;
        const string interpolatedMessage = $"Hola! {nombre}";
        
        Console.WriteLine(message);
        Console.WriteLine(interpolatedMessage);
        Console.WriteLine($"{nombre}, tu nombre tiene {nombre.Length} letras");
        Console.WriteLine($"Tu nombre en mayúscula es {nombre.ToUpper()}");
        Console.WriteLine($"Tu nombre en minúscula es {nombre.ToLower()}");

        var number = 13;
        Console.WriteLine(number.ToString());

        var isString = true;
        Console.WriteLine(isString.ToString());
    }
}