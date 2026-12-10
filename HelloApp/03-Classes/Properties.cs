namespace HelloApp;

public static partial class Program
{
    private static void Properties()
    {
        Animal ani = new Animal("Bosque");
        ani.Specie = "Lobo";
        ani.Age = 5;
        WriteLine($"Donde vive: {ani.Habitat} \nEspecie animal: {ani.Specie} \nSu categoría: {ani.Category}");
    }
}

public class Animal
{
    // Properties
    public string Specie { get; set; } = "Desconocida";
    public string Category { get; } = "Vertebrado";
    private int age;

    public int Age
    {
        get => age;
        set
        {
            if (value < 0) throw new ArgumentException("La edad no puede ser negativa");
            age = value;
        }
    }
    public string Habitat { get; }
    
    // Constructor
    public Animal(string habitat)
    {
        Habitat = habitat;
    }
}