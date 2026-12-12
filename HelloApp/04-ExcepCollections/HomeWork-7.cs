/*
=====================================
Análisis de Ventas con LINQ y Excepciones
=====================================
*/
// 🏆 Ejercicio:
// Desarrollar un sistema para analizar las ventas de una empresa usando colecciones y LINQ.
// Tendrás una clase "Sale" con las siguientes propiedades:
//  - Product (public)
//  - Category (public)
//  - Amount (public)
//
// También una lista con 6 ventas ficticias.
// Lo que tendrás que desarrollar es:
// 1. Filtrar y mostrar las ventas con monto superior a 1000.
// 2. Agrupar las ventas por categoría y calcular el total de ventas por categoría.
// 3. Manejar excepciones en caso de errores al procesar los datos.
namespace HelloApp;

public static partial class Program
{
    private static void SalesAnalysis()
    {
        // 3. Manejar excepciones en caso de errores al procesar los datos.
        try
        {
            List<Sale> sales = 
            [
                new("Laptop", "Electrónica", 1500),
                new("Teléfono", "Electrónica", 900),
                new("Silla", "Muebles", 1200),
                new("Escritorio", "Muebles", 800),
                new("Tablet", "Electrónica", 1300),
                new("Lámpara", "Iluminación", 400)
            ];
        
        
            // 1. Filtrar y mostrar las ventas con monto superior a 1000.
            WriteLine("Ventas con monto mayor a 1000:");
            List<Sale> higherThan1000 = sales.Where(s => s.Amount > 1000).ToList();
            higherThan1000.ForEach(s => WriteLine($"- Producto: {s.Product} ({s.Category}) - Monto: {s.Amount:C0}"));

            // 2. Agrupar las ventas por categoría y calcular el total de ventas por categoría.
            var salesByCategory = sales
                .GroupBy(s => s.Category)
                .Select(grupo => new
                {
                    Category = grupo.Key,
                    TotalAmount = grupo.Sum(s => s.Amount),
                }).ToList();
            
            WriteLine("\nTotal de ventas por categoría:");
            salesByCategory.ForEach(s => WriteLine($"- Categoria: {s.Category}, Total ventas: {s.TotalAmount:C0}"));
        }
        catch (Exception ex)
        {
            BackgroundColor = ConsoleColor.Red;
            WriteLine($"Error al procesar las ventas: {ex.Message}");
        }
    }
}

public class Sale(string product, string category, double amount)
{
    public string? Product { get; set; } = product;
    public string? Category { get; set; } = category;
    public double Amount { get; set; } = amount;
}