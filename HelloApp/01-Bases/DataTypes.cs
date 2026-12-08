namespace HelloApp;

public static partial class Program
{
    private static void Datatypes()
    {
        int integer = 20;
        double pi = 3.1416;
        bool boolean = true;
        char letter = 'C';
        string word = "Hello C#!";
        
        Console.WriteLine($"Entero: {integer}");
        Console.WriteLine($"Decimal: {pi}");
        Console.WriteLine($"Booleano: {boolean}");
        Console.WriteLine($"Caracter: {letter}");
        Console.WriteLine($"Cadena de texto: {word}");
    }
}