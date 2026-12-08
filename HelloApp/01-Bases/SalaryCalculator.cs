// 🏆 Ejercicio:
// Crear un programa que calcule el salario mensual de un trabajador
// - Pedir al usuario su nombre, horas trabajadas y tarifa por hora
// - Calcular el sueldo y mostrarlo en pantalla

using System.Globalization;

namespace HelloApp;

public static partial class Program
{
    private static void SalaryCalculator()
    {
        Console.WriteLine("Calculadora de salario\n");
        
        Console.Write($"Ingrese su nombre: ");
        string? name = Console.ReadLine();
        
        Console.Write($"Ingrese la cantidad de horas trabajadas: ");
        bool isIntegerNumber = int.TryParse(Console.ReadLine(), out int workedHours);
        
        Console.Write($"Ingrese el salario por hora: ");
        bool isDecimalNumber = decimal.TryParse(Console.ReadLine(), out decimal salaryPerHour);

        decimal total = workedHours * salaryPerHour;
        Console.WriteLine($"El salario para {name ?? "<no name>"} es de {total:C}");
    }
}