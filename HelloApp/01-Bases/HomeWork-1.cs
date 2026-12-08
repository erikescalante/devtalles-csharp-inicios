namespace HelloApp;

public static partial class Program
{
    private static void SalesReport()
    {
        var product = "Laptop";
        var quantitySold = 3;
        var unitPrice = 750.99M;
        decimal totalAmount = quantitySold * unitPrice;
        
        Console.WriteLine($"Producto: {product}");
        Console.WriteLine($"Cantidad vendida: {quantitySold}");
        Console.WriteLine($"Precio unitario: {unitPrice}");
        Console.WriteLine($"Total generado: {totalAmount:C}");
    }
}