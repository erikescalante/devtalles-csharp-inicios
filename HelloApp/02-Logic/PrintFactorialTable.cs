// 🏆 Ejercicio:
// Crear un método llamado `PrintFactorialTable` que reciba un número 
// y muestre el factorial de todos los números desde 1 hasta el número ingresado.
// Ejemplo: PrintFactorialTable(5);
// 1! = 1
// 2! = 2
// 3! = 6
// 4! = 24
// 5! = 120
namespace HelloApp;

public static partial class Program
{
    private static void PrintFactorialTable(int number)
    {
        if (number < 1)
        {
            WriteLine($"Número Inválido. No es posible calcular el factorial de {number}");
            return;
        }

        WriteLine($"Factorial del número {number} desde 1 hasta {number}:\n");
        long counter = 1;
        for (var i = 1; i <= number; i++)
        {
            counter *= i;
            WriteLine($"{i}! = {counter}");
        }
    }
}