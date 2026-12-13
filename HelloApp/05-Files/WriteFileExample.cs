using System.Globalization;

namespace HelloApp;

public static partial class Program
{
    private static void WriteFileExample()
    {
        /********Escribir sobre un archivo con la clase StreamWriter********/
        
        const string filePath = "./05-Files/EjemploEscritura.txt";
        const string content = "Esto se añadirá al final";

        // var streamWriter = new StreamWriter(filePath);  //Esto sobreescribe cada vez el archivo
        var streamWriter = new StreamWriter(filePath, append: true); // Este permite añadir nuevas líneas cada vez  
        
        streamWriter.WriteLine(content);
        streamWriter.WriteLine($"La hora actual es: { DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture) }");
        streamWriter.Dispose();
        WriteLine("Archivo creado y escrito exitosamente");
    }
}