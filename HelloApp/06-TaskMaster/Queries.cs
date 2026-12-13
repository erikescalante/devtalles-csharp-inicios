using BetterConsoles.Tables;
using BetterConsoles.Tables.Configuration;

namespace TaskMaster;
public class Queries(List<Task> tasks)
{
    // Properties
    private List<Task> Tasks { get; } = tasks;
    
    // Methods
    public void ListTasks()
    {
        ForegroundColor = ConsoleColor.DarkBlue;
        WriteLine("---------------Lista de tareas---------------");
        Table table = new("Id", "Descripción", "Estado");
        foreach (Task t in tasks.Where(t => !t.Deleted))
            table.AddRow(t.Id, t.Description, t.Completed ? "Completa" : "Pendiente");
        
        table.Config = TableConfig.MySqlSimple();
        
        Write(table.ToString());
        ReadKey();
    }

    public List<Task> AddTask()
    {
        try
        {
            ResetColor();
            Clear();
            WriteLine("-----------------Añadir tarea-----------------");
            
            Write("Descripción de la tarea: ");
            string description = ReadLine()?.Trim() ?? "";

            Task newTask = new(Utils.GenerateId(), description);
            tasks.Add(newTask);

            ForegroundColor = ConsoleColor.Green;
            WriteLine("Tarea añadida exitosamente");
            ResetColor();

            return tasks;
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al añadir la tarea: {ex.Message}");
            return tasks;
        }
    }

    public List<Task> MarkAsCompleted()
    {
        try
        {
            ResetColor();
            Clear();
            WriteLine("----------Marcar tarea como completa----------");
            
            Write("Id de tarea que desea marcar como completa: ");
            string id = ReadLine()?.Trim() ?? "";

            Task? t = tasks.Find(t => t.Id == id);
            if (t is null)
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("No se encontró la tarea con el ID proporcionado");
                ResetColor();
                return tasks;
            }

            t.Completed = true;
            t.ModifiedAt = DateTime.Now;
            
            ForegroundColor = ConsoleColor.Green;
            WriteLine("Tarea marcada como completa exitosamente");
            ResetColor();

            return tasks;
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine(ex.Message);
            return tasks;
        }
    }
    
    public List<Task> EditTask()
    {
        try
        {
            ResetColor();
            Clear();
            WriteLine("----------------Modificar tarea----------------");
            
            Write("Id de tarea que desea modificar: ");
            string id = ReadLine()?.Trim() ?? "";

            Task? t = tasks.Find(t => t.Id == id);
            if (t is null)
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("No se encontró la tarea con el ID proporcionado");
                ResetColor();
                return tasks;
            }
            Write("Nueva descripción de la tarea: ");
            string description = ReadLine()?.Trim() ?? "";
            
            t.Description = description; 
            t.ModifiedAt = DateTime.Now;
            
            ForegroundColor = ConsoleColor.Green;
            WriteLine("Tarea modificada exitosamente");
            ResetColor();

            return tasks;
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine(ex.Message);
            return tasks;
        }
    }
    
    public List<Task> RemoveTask()
    {
        try
        {
            ResetColor();
            Clear();
            WriteLine("----------------Eliminar tarea----------------");
            
            Write("Id de tarea que desea eliminar: ");
            string id = ReadLine()?.Trim() ?? "";

            Task? t = tasks.Find(t => t.Id == id);
            if (t is null)
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("No se encontró la tarea con el ID proporcionado");
                ResetColor();
                return tasks;
            }

            t.Deleted = true;   // Soft delete
            t.ModifiedAt = DateTime.Now;
            
            ForegroundColor = ConsoleColor.Green;
            WriteLine("Tarea eliminada exitosamente");
            ResetColor();

            return tasks;
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine(ex.Message);
            return tasks;
        }
    }

    public void TasksByState()
    {
        Clear();
        try
        {
            ResetColor();
            WriteLine("---------------Tarea por estado---------------");
            WriteLine("1. Completadas");
            WriteLine("2. Pendientes");
            Write("Ingrese la opción deseada: ");
            string taskState = ReadLine()?.Trim() ?? "";

            if (taskState != "1" && taskState != "2")
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("Opción inválida");
                ResetColor();
                return;
            }

            bool completed = taskState == "1"; //flag útil para el filtro por LINQ 
            List<Task> filteredTasks = tasks.
                Where(t => t.Completed == completed).ToList();

            if (filteredTasks.Count == 0)
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("No se encontraron tareas con el estado solicitado");
                ResetColor();
                return;
            }

            ForegroundColor = completed
                ? ConsoleColor.Green
                : ConsoleColor.Yellow;
            
            Table table = new("Id", "Descripción", "Estado");
            foreach (Task t in filteredTasks.Where(t => !t.Deleted))
                    table.AddRow(t.Id, t.Description, t.Completed ? "Completa" : "Pendiente");

            table.Config = TableConfig.MySqlSimple();
        
            Write(table.ToString());
            ReadKey();
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al filtrar las tareas: {ex.Message}");
        }
    }
    
    public void TasksByDescription()
    {
        Clear();
        try
        {
            ResetColor();
            WriteLine("-------------Tarea por descripción-------------");
            Write("Ingrese la descripción de la tarea a buscar: ");
            string? description = ReadLine()?.Trim();

            List<Task> matchingTasks = tasks
                .FindAll(t => description != null && t.Description.Contains(description, StringComparison.OrdinalIgnoreCase));
            
            if (matchingTasks.Count == 0)
            {
                ForegroundColor = ConsoleColor.Red;
                WriteLine("No se encontraron tareas con la descripción proporcionada");
                ResetColor();
                return;
            }
            
            Table table = new("Id", "Descripción", "Estado");
            foreach (Task t in matchingTasks.Where(t => !t.Deleted))
                table.AddRow(t.Id, t.Description, t.Completed ? "Completa" : "Pendiente");

            table.Config = TableConfig.MySqlSimple();
        
            Write(table.ToString());
            ReadKey();
        }
        catch (Exception ex)
        {
            ForegroundColor = ConsoleColor.Red;
            WriteLine($"Ocurrió un error al filtrar las tareas: {ex.Message}");
        }
    }
}