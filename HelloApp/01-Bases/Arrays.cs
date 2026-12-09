namespace HelloApp;

public static partial class Program
{
    private static void Arrays()
    {
        var numbers = new int[5];
        numbers[0] = 1;
        numbers[1] = 3;
        
        // Directa
        int[] numbersArray = [5, 10, 15, 20, 25, 30];
        
        // Índice
        Console.WriteLine($"Primer elemento: {numbersArray[0]}");
        Console.WriteLine($"Tercer elemento: {numbersArray[2]}");
        
        // Tamaño del array/arreglo
        Console.WriteLine($"El número de elementos en numbersArray es: {numbersArray.Length}");
        
        // Desde el final del arreglo (^)
        Console.WriteLine($"Último elemento: {numbersArray[^1]}");
        Console.WriteLine($"Ante último elemento: {numbersArray[^2]}");
        
        // Rangos para obtener sub-arreglos
        int[] firstThree = numbersArray[..3];
        int[] fromIndexTwo = numbersArray[2..];

        foreach (int n in firstThree) 
            Console.WriteLine(n);
        
        foreach (int n in fromIndexTwo ) 
            Console.WriteLine(n);
    }
}