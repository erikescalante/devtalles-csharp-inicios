namespace HelloApp;

public static partial class Program
{
    // private static void FileExample()
    // {
    //     var filePath = "./05-Files/Ejemplo.txt";
    //     var newFilePath = "./05-Files/EjemploCopia.txt";
    //     /***********Lectura del archivo txt completo concatenado como un string*********/
    //     string content = File.ReadAllText(filePath);
    //     // WriteLine(content);
    //
    //     /*******Lectura línea por línea del archivo txt donde cada línea es un string*******/
    //     string[] lines = File.ReadAllLines(filePath);
    //     // foreach (string line in lines) WriteLine(line);
    //     // WriteLine(lines[1]);
    //     
    //     /**********Copiar sobre un nuevo archivo, crea uno nuevo si no existe***********/
    //     File.Copy(sourceFileName: filePath, destFileName: newFilePath, overwrite: true);
    //     ReadKey();
    //     
    //     /****************Eliminar el archivo con el nombre especificado*******************/
    //     File.Delete(newFilePath);
    // }

    private static void FileExample2()
    {
        var filePath = "./05-Files/Example.txt";
        var newFilePath = "./05-Files/CopyExample.txt";

        string[] lines =
        [
            "Hola",
            "Mi",
            "Nombre",
            "Es",
            "Erik",
            "Escalante"
        ];
        File.WriteAllLines(filePath, lines);
        List<string> linesFromFile = [.. File.ReadAllLines(filePath)];
        linesFromFile.ForEach(WriteLine);
        
        if(File.Exists(newFilePath)) 
            File.Delete(newFilePath);
        File.Copy(sourceFileName: filePath, destFileName: newFilePath, overwrite: true);
    }
}