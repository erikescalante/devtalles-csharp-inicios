namespace HelloApp;

public static partial class Program
{
    private static void ListDictionary()
    {
        //Listas (List<T>)
        var names = new List<string>()
        {
            "Ana",
            "Carlos",
            "Juan"
        };
        names.Add("Lucia");
        
        Console.WriteLine($"Total de nombres: {names.Count}\n");
        foreach(string name in names) 
            Console.WriteLine(name);

        names.Remove("Ana");
        bool isAnaPresent = names.Contains("Ana");
        Console.WriteLine( isAnaPresent
            ? "\nAna está presente"
            : "\nAna no está presente"
            );
        
        //Dictionary
        var students = new Dictionary<int, string>()
        {
            { 1, "Ana" },
            { 2, "Felipe" },
            { 3, "Elena" }
        };
        Console.WriteLine($"\nEl estudiante con ID 1 es: {students[1]}\n");
        
        
        foreach (KeyValuePair<int, string> student in students)
            Console.WriteLine(student);
        
        foreach (KeyValuePair<int, string> student in students)
            Console.WriteLine($"{student.Key}) {student.Value}");
        
    }
}