namespace HelloApp;

public static partial class Program
{
    private static void Collections()
    {
        // List<string> names = ["Pedro", "Luis", "Pablo"];
        // names.Add("Ana");
        // names.ForEach(WriteLine);
        // WriteLine("\nDespues de remover a Luis: ");
        // names.ForEach(WriteLine);

        // Dictionary<int, string> students = new()
        // {
        //     { 1, "Ana" },
        //     { 2, "Carlos" },
        //     { 3, "Pablo" }
        // };
        // students.Add(4, "Roberto");
        // foreach (var student in students)
        //     WriteLine($"Clave: {student.Key}, Valor: {student.Value}");
        //
        // students.Remove(1);
        // WriteLine("\nDespues de remover a Ana: ");
        // foreach (var student in students)
        //     WriteLine($"Clave: {student.Key}, Valor: {student.Value}");


        HashSet<string> users = ["Luis", "Pedro", "Pablo"];
        users.Add("Melisa");
        users.Add("María");
        users.Add("Luis");  //no lo añade, porque ya existe
        foreach (string user in users)
            WriteLine(user);
        
    }
}