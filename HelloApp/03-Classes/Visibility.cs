namespace HelloApp;

public static partial class Program
{
    private static void Visibility()
    {
        Jedi jedi = new();
        jedi.PowerLevel = 5000;
        jedi.LightSaberColour = "Azul";
        // jedi.UseForce();
        // WriteLine(jedi.PublicField);
        // WriteLine(jedi._privateField);
        // WriteLine(jedi.ProtectedField);
        // jedi.RevealSecrets();
        
        Sith sith = new();
        sith.PowerLevel = 5000;
        sith.LightSaberColour = "Rojo";
        sith.UseForce();
    }
}

interface IForceUser
{
    int PowerLevel { get; set; }
    string? LightSaberColour { get; set; }
    void UseForce();
}

public class Jedi: IForceUser
{
    // Properties
    public string PublicField = "Soy un Jedi y mi poder es conocido";
    private string _privateField = "Mis pensamietos mas profundos son privados";
    protected string ProtectedField = "El lado oscuro no debe conocer mis secretos";
    
    public int PowerLevel { get; set; }
    public string? LightSaberColour { get; set; }
    
    // Methods
    public void UseForce() => WriteLine($"Soy un Jedi con un sable de luz {LightSaberColour} y mi nivel de poder es {PowerLevel}");
    private void Meditate() => WriteLine("Estoy en profunda meditación con la fuerza");
    protected void Train() => WriteLine("Estoy entrenando para convertirme en el mejor Jedi");

    public void RevealSecrets()
    {
        WriteLine(ProtectedField);
        WriteLine(_privateField);
    }
}

public class Sith : Jedi, IForceUser
{
    // Methods
    public void ShowProtected()
    {
        WriteLine(ProtectedField);
        Train();
    }
    
    public new void UseForce() => WriteLine($"Soy un Sith con un sable de luz {LightSaberColour} y mi nivel de poder es {PowerLevel}");
}