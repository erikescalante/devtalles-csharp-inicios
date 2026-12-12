namespace HelloApp;

public static partial class Program
{
    private static void Linq()
    {
        List<int> numbers = [1, 2, 3, 4, 5, 6];
        List<int> evenNumbers = [];

        foreach (int n in numbers)
            if (n % 2 == 0) 
                evenNumbers.Add(n);
        
        // LINQ:
        
        // Sintaxis de consulta
        var evenNumbersQuery = 
            from num in numbers 
            where num % 2 == 0 
            select num;
        
        // Sintaxis de método
        var evenNumbersMethod = numbers.Where(number => number % 2 == 0);

        // foreach (var number in evenNumbers ) WriteLine(number);
        // foreach (var number in evenNumbersQuery ) WriteLine(number);
        foreach (var number in evenNumbersMethod ) WriteLine(number);
        
    }
}