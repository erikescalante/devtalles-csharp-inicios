namespace HelloApp;

public static partial class Program
{
    private static void Generics()
    {
        string[] names = ["Juan", "Luis", "Diana"];
        int[] numbers = [1, 2, 3, 4];
        
        // Console.WriteLine($"El tamaño del arreglo numérico es: {GetIntArrayLenght(numbers)}");
        // Console.WriteLine($"El tamaño del arreglo de nombres es: {GetStringArrayLenght(names)}");
        
        Console.WriteLine($"El tamaño del arreglo numérico es: {GetArrayLenght(numbers)}");
        Console.WriteLine($"El tamaño del arreglo de nombres es: {GetArrayLenght(names)}");

        var numberBox = new Box<int>() { Content = 50 };
        var stringBox = new Box<string>() { Content = "Soy texto" };
        numberBox.Show();
        stringBox.Show();
    }

    // Métodos sin el uso de genéricos
    private static int GetIntArrayLenght(int[] array) => array.Length;
    private static int GetStringArrayLenght(string[] array) => array.Length;
    
    // Método genérico
    private static int GetArrayLenght<T>(T[] array) => array.Length;
}

public class Box<T>
{
    // Variable
    public T? Content { get; set; }
    
    // Métodos
    public void Show() => Console.WriteLine($"Contenido: {Content}");
}