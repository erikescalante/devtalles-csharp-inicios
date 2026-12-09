namespace HelloApp;

public static partial class Program
{
    private static void DataStructures()
    {
        var pedro = new User { Name = "Pedro", Age = 21 };
        pedro.Greet();

        var punto = new Point() { X = 30, Y = 20 };
        Console.WriteLine($"Punto: x = {punto.X}, y = {punto.Y}");

        var nokia = new CellPhone("Nokia 225", 2024);
        Console.WriteLine(nokia);
    }
}

//Classes
class User
{
    //variables
    public string? Name { get; set; }
    public int Age { get; set; }

    //methods
    public void Greet() =>
        Console.WriteLine($"Hola! Soy el usuario {this.Name} y tengo {this.Age} años");
}

//Structs
public struct Point
{
    public int? X { get; set; }
    public int? Y { get; set; }
}

//Records
public record CellPhone(string Model, int Year);





