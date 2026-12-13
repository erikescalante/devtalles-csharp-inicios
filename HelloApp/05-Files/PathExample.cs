namespace HelloApp;

public static partial class Program
{
    private static void PathExample()
    {
        const string filePath = "./05-Files/Ejemplo.txt";
        
        string fileName = Path.GetFileName(filePath);
        WriteLine($"Nombre del archivo: {fileName}");
        
        string fileExtension = Path.GetExtension(filePath);
        WriteLine($"Extensión del archivo: {fileExtension}");
        
        string directoryName = Path.GetDirectoryName(filePath) ?? string.Empty;
        WriteLine($"Nombre del directorio: {directoryName}");
        
        string combinedPath = Path.Combine("C:", "User", "Documents", "Ejemplo.txt");
        WriteLine($"Ruta combinada: {combinedPath}");
        
        string cullFilePath = Path.GetFullPath(filePath);
        WriteLine($"Ruta completa del archivo: {cullFilePath}");
    }
}