namespace TaskMaster;
public static partial class Program
{
    private static FileActions<Task> _fileActions  = new("./06-TaskMaster/tasks.json");
    private static List<Task> _tasks = _fileActions.ReadFile();
    private static Queries _queries = new (_tasks);
    
    public static void TaskMaster()
    {
        Clear();
        var salir = false;
        while (!salir)
        {
            ForegroundColor = ConsoleColor.White;
            WriteLine("\n------Menú de tareas------\n");
            WriteLine("1. Listar tareas");
            WriteLine("2. Añadir tarea");
            WriteLine("3. Marcar tarea como completada");
            WriteLine("4. Editar tarea");
            WriteLine("5. Eliminar tarea");
            WriteLine("6. Consultar tareas por estado");
            WriteLine("7. Consultar tarea por descripción");
            WriteLine("8. Salir");
            Write("\nSeleccione una opción: ");

            switch (ReadLine()?.Trim())
            {
                case "1":
                    _queries.ListTasks();
                    break;
                case "2":
                    AddTask();
                    break;
                case "3":
                    MarkAsCompleted();
                    break;
                case "4":
                    EditTask();
                    break;
                case "5":
                    RemoveTask();
                    break;
                case "6":
                    _queries.TasksByState();
                    break;
                case "7":
                    _queries.TasksByDescription();
                    break;
                case "8":
                    salir = true;
                    Clear();
                    break;
                default:
                    Clear();
                    ForegroundColor = ConsoleColor.Red;
                    Write("Opción no válida. Intente nuevamente...");
                    ResetColor();
                    break;
            }
        }
    }
    
    private static void AddTask()
    {
        try
        {
            List<Task> tasks = _queries.AddTask();
            _fileActions.WriteFile(tasks);
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al añadir la tarea: {ex.Message}");
        }
    }

    private static void MarkAsCompleted()
    {
        try
        {
            List<Task> tasks = _queries.MarkAsCompleted();
            _fileActions.WriteFile(tasks);
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al marcar la tarea como completa: {ex.Message}");
        }
    }
    
    private static void EditTask()
    {
        try
        {
            List<Task> tasks = _queries.EditTask();
            _fileActions.WriteFile(tasks);
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al editar tarea: {ex.Message}");
        }
    }
    
    private static void RemoveTask()
    {
        try
        {
            List<Task> tasks = _queries.RemoveTask();
            _fileActions.WriteFile(tasks);
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al eliminar tarea: {ex.Message}");
        }
    }
    
}