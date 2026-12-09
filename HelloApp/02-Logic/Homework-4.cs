namespace HelloApp;

public static partial class Program
{
    private static void PrintMultiplicationTable(int number, int tableLimit = 10)
    {
        WriteLine($"La tabla de multiplicar del número {number} desde 1 hasta {tableLimit}:\n");
        for (var i = 1; i <= tableLimit; i++)
        {
            WriteLine($"{number} x {i} = {number * i}");
        } 
        
    }
}