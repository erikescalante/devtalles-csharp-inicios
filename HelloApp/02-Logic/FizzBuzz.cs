// 🏆 Ejercicio:
// Implementar un programa que recorra los números del 1 al 100.
// Consideraciones:
// Aplicar la lógica de FizzBuzz:
// - Si un número es divisible por 3, imprimir "Fizz".
// - Si un número es divisible por 5, imprimir "Buzz".
// - Si un número es divisible por 3 y 5, imprimir "FizzBuzz".
// - En cualquier otro caso, imprimir el número.
// 💡 Pista:
// - El orden de las condiciones es clave.
// Piensa en cómo asegurarte de que "FizzBuzz" se imprima antes que "Fizz" o "Buzz".
namespace HelloApp;

public static partial class Program
{
    private static void FizzBuzz()
    {
        for (var i = 1; i <= 100; i++)
        {
            bool fizz = i % 3 == 0;
            bool buzz = i % 5 == 0;
            
            if(fizz && buzz) WriteLine("FizzBuzz");
            else if (fizz) WriteLine("Fizz");
            else if (buzz) WriteLine("Buzz");
            else WriteLine(i);
        }
    }
}