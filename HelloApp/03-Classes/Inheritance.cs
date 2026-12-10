namespace HelloApp;

public static partial class Program
{
    private static void Inheritance()
    {
        HogwartsStudent student = new() { Name = "Harry Potter", House = "Gryffindor" };
        HogwartsProfessor professor = new() { Name = "Severus Snape", Subject = "Pociones" };
        
        student.Greet();
        student.ShowHouse();
        
        professor.Greet();
        professor.MySubject();
    }
}

public class Character
{
    // Properties
    public string? Name { get; set; }
    
    // Methods
    public virtual void Greet() => WriteLine($"Hola! soy {Name}");
}

public class HogwartsStudent : Character
{
    //Properties
    public string? House { get; set; }
    
    //Method
    public void ShowHouse() => WriteLine($"Pertenezco a la casa {House} en Hogwarts");
    public override void Greet() => WriteLine($"Hola! soy el estudiante {Name}");
}

public class HogwartsProfessor : Character
{
    //Properties
    public string? Subject { get; set; }
    
    //Method
    public void MySubject() => WriteLine($"Enseño {Subject} en Hogwarts");
    public override void Greet() => WriteLine($"Hola! soy el profesor {Name}");
}