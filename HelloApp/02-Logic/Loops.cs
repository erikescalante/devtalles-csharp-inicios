namespace HelloApp;

public static partial class Program
{
    private static void Loops()
    {
        // Bucle While
        WriteLine("---Bucle While---");
        var counter = 1;
        while (counter <= 5)
        {
            WriteLine($"Iteración: {counter}");
            counter++;
        }
        
        // Bucle Do-While
        WriteLine("\n---Bucle Do While---");
        var iterator = 0;
        do
        {
            WriteLine($"Iteración: {iterator}");
            iterator++;
        } while (iterator < 3);
        
        // Bucle For
        WriteLine("\n---Bucle For---");
        for(var i = 0; i <= 5; i++) WriteLine($"Iteración: {i}");
        
        // Bucle Foreach
        WriteLine("\n---Bucle Foreach sobre arreglo---");
        string[] fruits = ["Manzana", "Banana", "Naranja"];
        foreach(string f in fruits) WriteLine(f);

        WriteLine("\n---Bucle Foreach sobre lista List<T>---");
        List<string> names = ["Erik", "Fede", "Julio", "Flor"];
        foreach(string n in names) WriteLine(n); 
    }
}