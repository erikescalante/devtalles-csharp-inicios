namespace HelloApp;

public static partial class Program
{
    private static void HandleNullables()
    {
        // No nulificable
        string firstname = "Erik";
        
        // Nulificable
        string? lastname = null;
        
        Console.WriteLine($"Nombre: {firstname}");
        Console.WriteLine(lastname is null 
            ? "Apellido no especificado"
            : $"Apellido: {lastname}"
        );  

        // Operador de coalescencia nula ??
        Console.WriteLine($"Apellido: {lastname ?? "Apellido no especificado ??"}");
        
        // Operador de accedo nulo seguro ?.
        string? text = null;
        // Console.WriteLine(text.Length);
        Console.WriteLine(text?.Length); // El operador de acceso nulo hace que no se rompa el programa
        Console.WriteLine("...El programa sigue ejecutandose");
    }
}