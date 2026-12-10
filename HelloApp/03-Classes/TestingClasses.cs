namespace HelloApp;

public static partial class Program
{
    private static void TestingClass()
    {
        //Instanciación
        
        //1
        Vehicle toyota = new Vehicle();
        toyota.Brand = "Toyota";
        toyota.Model = "Corolla";
        toyota.Year= 2024;
        
        toyota.ShowInfo();
        
        //2
        Vehicle onda = new Vehicle
        {
            Brand = "Onda",
            Model = "Civic",
            Year = 2022
        };
        onda.ShowInfo();
        
        //3
        Vehicle renault = new Vehicle("Renault", "9", 1995);
        renault.ShowInfo();
    }
}

public class Vehicle
{
    // Properties
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int Year { get; set; }
    
    // Constructor
    public Vehicle(){}
    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }
    
    // Methods
    public void ShowInfo() => WriteLine($"Este vehiculo es un {Brand} {Model} del año {Year}");
}