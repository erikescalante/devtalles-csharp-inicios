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
        foreach (Task t in tasks)
        {
            if(!t.Deleted) 
                table.AddRow(t.Id, t.Description, t.Completed ? "Completa" : "Pendiente");
        }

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
}