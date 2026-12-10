namespace HelloApp;

public static partial class Program
{
    private static void ProductSalesDemo()
    {
        Inventory inventory = new();
        Product laptop = new(name: "Laptop", price: 1199.99M, stock: 5);
        Product mouse = new(name: "Mouse", price: 100M, stock: 10);
        inventory.AddProduct(laptop);
        inventory.AddProduct(mouse);
        inventory.ShowInventory();
    
        laptop.Sell(1);
        inventory.ShowInventory();
    }
}

public class Product(string name, decimal price, int stock)
{
    // Properties
    public string? Name { get; set; } = name;
    public decimal Price { get; set; } = price;
    public int Stock { get; set; } = stock;
    
    // Method
    public void ShowInfo() => WriteLine($"Producto: {Name} \nPrice: {Price} \nStock: {Stock}");

    public bool Sell(int quantity)
    {
        if (quantity <= 0) return false;
        if (Stock < quantity)
        {
            WriteLine($"No hay suficiente stock de {Name}");
            return false;
        }

        WriteLine($"Venta realizada correctamente: {quantity} unidades de {Name}");
        Stock -= quantity;
        return true;
    }
}

public class Inventory
{
    // Properties
    private List<Product> _products = [];
    
    //Methods
    public void AddProduct(Product p) => _products.Add(p);

    public void ShowInventory()
    {
        WriteLine("\nInventario de productos:");
        foreach(Product p in _products) p.ShowInfo();
        // _products.ForEach(p => p.ShowInfo());
    }
}