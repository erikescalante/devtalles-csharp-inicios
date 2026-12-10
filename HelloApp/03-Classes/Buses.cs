/*
=============
🏆 Ejercicio
=============
*/
// 1. Crear una clase "Bus" con las siguientes propiedades:
//    - Brand (public)
//    - Model (public)
//    - Year (public)
//    - Price (public)
//    - TotalKilometers (public)
//
// 2. Implementar un constructor para inicializar los valores.
// 3. Agregar un método "Drive(int kilometers)" que aumente el kilometraje.
// 5. Agregar un método "ShowPrice()" que nos devuelva el precio del bus.
// 6. Crear una clase "Fleet" que administre una lista de buses.
//    - Método para agregar buses a la flota.
//    - Método mostrar el listado de buses.
//
// 7. Instanciar al menos tres objetos de la clase Bus, agregarlos a la Fleet y simular la conducción de 5000.
// 8. Mostrar los detalles de la flota antes y después de la conducción.
namespace HelloApp;

public static partial class Program
{
    private static void BusFleet()
    {
        Fleet flota = new();
        var b1 = new Bus("Mercedes Benz","X", 2026, 1200, 0);
        var b2 = new Bus("Mercedes Benz","Y", 2025, 1100, 0);
        var b3 = new Bus("Mercedes Benz","Z", 2021, 1000, 0);
        flota.AddBus(b1);
        flota.AddBus(b2);
        flota.AddBus(b3);
        
        flota.ShowBuses();
        b1.Drive(5000);
        b2.Drive(5000);
        b3.Drive(5000);
        flota.ShowBuses();
    }
}

public class Bus(string brand, string model, int year, decimal price, int totalKilometres)
{
    // Properties
    public string Brand { get; set; } = brand;
    public string Model { get; set; } = model;

    public int Year
    {
        get;
        set
        {
            if (value < 1900) throw new ArgumentException("El año del bus es demasiado antiguo");
            field = value;
        }
    } = year;

    public decimal Price
    {
        get;
        set
        {
            if (value < 0) throw new ArgumentException("El precio de un bus no puede ser negativo");
            field = value;
        }
    } = price;

    public int TotalKilometres
    {
        get;
        set
        {
            if (value < 0) throw new ArgumentException("El bus no puede tener kilometraje negativo");
            field = value;
        }
    } = totalKilometres;
    
    // Methods
    public bool Drive(int kilometers)
    {
        if (kilometers < 0) return false;

        TotalKilometres += kilometers;
        return true;
    }
    public void ShowPrice() => WriteLine($"Precio del bus: {Price:C}");
    public void ShowInfo() => WriteLine($"Marca {Brand}, Modelo: {Model}, Año: {Year}, Kilometraje: {TotalKilometres:N0}");
}

public class Fleet
{
    // Properties
    private List<Bus> _buses = [];
    
    // Methods
    public void AddBus(Bus b) => _buses.Add(b);

    public void ShowBuses()
    {
        if (_buses.Count == 0)
        {
            WriteLine("No hay buses en la flota");
            return;
        }
        WriteLine("Flota de buses:\n");
        _buses.ForEach(b => b.ShowInfo());
    } 
}