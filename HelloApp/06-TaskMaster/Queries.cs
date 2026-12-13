namespace TaskMaster;
public class Queries(List<Task> tasks)
{
    // Properties
    private List<Task> Tasks { get; } = tasks;
    
    // Methods
    public void ListTasks()
    {
        ForegroundColor = ConsoleColor.DarkBlue;
        WriteLine("-----Lista de tareas-----");
        foreach (Task t in tasks)
        {
            WriteLine("\n{0,-8} {1,-35} {2,-15}", "Id", "Descripción", "Completado");
            WriteLine(new string('-', 58));
            WriteLine("\n{0,-8} {1,-35} {2,-15}", t.Id, t.Description, t.Completed);
            
            
            
            
        }
        
    }
}