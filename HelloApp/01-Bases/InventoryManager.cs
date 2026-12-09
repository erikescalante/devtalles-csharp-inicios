// 🏆 Ejercicio:
// - Mostrar el inventario actualizado después de cada compra. 
// - Crear un menu con las opciones de 1. Comprar producto y 2. Salir.
namespace HelloApp;

public static partial class Program
{
    private static void InventoryManager()
    {
        string[] products = ["Monitor", "Mouse", "Teclado"];
        int[] stock = [10, 25, 30];
        decimal[] prices = [250.50M, 20.50M, 45.00M];
        
        Console.WriteLine("1. Comprar producto \n2. Salir");
        Console.Write("\nIngrese una opción: ");
        string? option = Console.ReadLine()?.Trim();

        switch (option)
        {
            case "1":
                Console.WriteLine("\nInventario de productos");
                Console.WriteLine("-----------------------");
                for (var i = 0; i < products.Length; i++)
                {
                    Console.WriteLine($"Producto {products[i]}, Stock {stock[i]}, Precio: {prices[i]:C}");
                }
        
                Console.Write("\nIngrese el producto que desea comprar: ");
                string? searchedProduct = Console.ReadLine()?.Trim();
        
                Console.Write("\nIngrese la cantidad que desea comprar: ");
                int quantity = int.Parse(Console.ReadLine()!);
                int? stockRestante = null;

                for (var i = 0; i < products.Length; i++)
                {
                    if (products[i].Equals(searchedProduct, StringComparison.OrdinalIgnoreCase))
                    {
                        stockRestante = stock[i];
                        if (quantity <= stock[i])
                        {
                            decimal total = quantity * prices[i];
                            Console.WriteLine($"Compra exitosa. Total a pagar: {total:C}");
                            stockRestante -= quantity;
                            stock[i] = (int)stockRestante;
                        }
                        else
                        {
                            Console.WriteLine("No hay suficiente stock disponible");
                        }
                    }
                }
                Console.WriteLine(stockRestante is not null 
                    ? $"El stock restante para el producto {searchedProduct} es: {stockRestante}"
                    : "El producto solicitado no existe en nuestro sistema"
                    );
                
                break;
            case "2" or null:
                Console.WriteLine("Gracias por su visita");
                break;
            default:
                Console.WriteLine("Entrada invalida");
                break;
        }
    }
}