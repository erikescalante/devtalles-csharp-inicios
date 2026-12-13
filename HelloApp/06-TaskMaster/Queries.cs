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
}