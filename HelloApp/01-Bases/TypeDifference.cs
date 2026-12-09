namespace HelloApp;

public static partial class Program
{
    private static void TypeDifference()
    {
        var x = 5;
        int y = x;
        y = 15;
        
        Console.WriteLine("------------Tipos de datos de valor-------------");
        Console.WriteLine($"x: {x}, y: {y}");

        var person1 = new Person() { Name = "Erik" };
        Person person2 = person1;
        person2.Name = "Fede";
        
        Console.WriteLine("\n----------Tipos de datos de referencia-----------");
        Console.WriteLine($"person1.Name: {person1.Name} \nperson2.Name: {person2.Name}");
    }
}

public class Person
{
    public string? Name { get; set; }
}