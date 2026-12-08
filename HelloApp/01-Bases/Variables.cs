namespace HelloApp;

public static partial class Program
{
    private static void Variables()
    {
        string nombre = "Aoi Todo";
        int edad = 18;
        bool esEstudiante = true;
        Console.WriteLine($"{nombre} tiene {edad} años y" + (esEstudiante ? " " : " no ") + "es estudiante");
    }
}