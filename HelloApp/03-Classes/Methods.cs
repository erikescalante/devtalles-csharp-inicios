namespace HelloApp;

public static partial class Program
{
    private static void Methods()
    {
        var car = new Car
        {
            Model = "Yaris",
            Year = 2022
        };
        WriteLine(car.ShowInfo());
        car.ShowMessage();
        car.ShowMessage("Cambiando de modelo");
        car.ChangeModel("Patrol");
        WriteLine(car.ShowInfo());
        
        Car.GeneralInfo();
    }
    
    private static void ObjectCreation()
    {
        // Mediante constructor
        Car carrito0 = new Car("Ferrari0", 2019);
        Car carrito1 = new("Ferrari", 2020);
        Car carrito2 = new(model: "Ferrari2", year: 2021);
        Car carrito3 = new(year: 2022, model: "Ferrari3");

        // Mediante la sintaxis simplificada
        Car otroCarrito = new() { Model = "cadillac", Year = 1980 };    //Constructor por defecto (sin parámetros)
        Car otroCarrito2 = new Car{ Model = "cadillac", Year = 1980 };  //Constructor con parámetros

        // Lista de objetos
        List<Car> carros =
        [
            new Car() { Model = "Duster", Year = 2021 },
            new Car() { Model = "Step Way", Year = 2019 },
            new Car() { Model = "Capture", Year = 2000 }
        ];
        
        // Destructor (~)
        
    }
}

public class Car
{
    // Properties
    public string? Model { get; set; }
    public int Year { get; set; }
    
    // Constructor
    public Car(){}

    public Car(string model, int year)
    {
        Model = model;
        Year = year;
    }
    
    // Destructor (~)
    ~Car()
    {
        WriteLine("Destructor invocado. Recurso liberado");
    }
    
    // Methods
    public void ChangeModel(string newModel) => Model = newModel;
    public string ShowInfo() => $"Automóvil: {Model}, Año: {Year}";
    
    public void ShowMessage() => WriteLine("Este es un automóvil");
    public void ShowMessage(string message) => WriteLine(message);

    public static void GeneralInfo() => WriteLine("El automóvil es uno de los medios de transporte más utilizados");
}