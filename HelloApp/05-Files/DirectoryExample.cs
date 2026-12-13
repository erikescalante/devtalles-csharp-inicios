namespace HelloApp;

public static partial class Program
{
    private static void DirectoryExample()
    {
        //Nota: Para probar el código eliminar el/los directorios especificados debajo
        //Nota 2: Tener paciencia, el programa tarda un poco en crear/eliminar los directorios
        
        
        /********Crear un nuevo directorio, solo en caso de que no exista********/
        const string directoryPath = "./05-Files/";
        Directory.CreateDirectory($"{directoryPath}DirEjemplo/AnotherDir");
        ReadKey();
        
        /********Verificar si existe el directorio de la ruta especificada********/
        if(Directory.Exists($"{directoryPath}DirEjemplo/AnotherDir")) 
            WriteLine("El directorio ya existe!");
        ReadKey();
        
        /***************Eliminar el directorio de la ruta especificada******************/
        Directory.Delete($"{directoryPath}DirEjemplo/AnotherDir");
        ReadKey();
        Directory.Delete($"{directoryPath}DirEjemplo"); // Si se quiere borrar un directorio no vacio: recursive: true

    }
}