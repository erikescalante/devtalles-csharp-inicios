namespace HelloApp;

public static partial class Program
{
    private static void Operators()
    {
        var number = 15;
        bool isEven = number % 2 == 0;
        bool isGreaterThan10 = number > 10;

        if(isEven && isGreaterThan10) 
            Console.WriteLine($"El número {number} es par y mayor a 10");
        else if(!isEven && isGreaterThan10) 
            Console.WriteLine($"El número {number} es impar y mayor a 10");
        else 
            Console.WriteLine($"El número {number} no cumple con las condiciones");
        
        // Operador ternario (? :)
        var age = 21;
        string category = age > 18
            ? "Adulto"
            : "Menor";
        
        Console.WriteLine(category);
    }
}