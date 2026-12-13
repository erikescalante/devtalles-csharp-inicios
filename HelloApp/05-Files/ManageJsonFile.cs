using System.Text.Json;

namespace ManageJsonFile;

public class Character
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Alias { get; set; }
    public string? Team { get; set; }
}

public static partial class Program
{
    public static void ManageJsonFile()
    {
        const string filePath = "./05-Files/characters.json";
        
        List<Character> characters =
        [
            new() { Id = 1, Name = "Peter Parker", Alias = "Spider", Team = "Avengers" },
            new() { Id = 2, Name = "Tony Stark", Alias = "Iron Man", Team = "Avengers" },
            new() { Id = 3, Name = "Steve Rogers", Alias = "Capitán América", Team = "Avengers" }
        ];

        
        /***Serialización: Crea un archivo Json a partir de la lista de Characters de arriba***/
        string characterJson = JsonSerializer.Serialize(characters, new JsonSerializerOptions {WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping});
        
        /****Creamos el archivo json*****/
        File.WriteAllText(path: filePath, contents: characterJson);

        
        /***Deserialización: Hacemos una lista de Characters desde el archivo Json creado previamente***/
        string charactersFromFile = File.ReadAllText(filePath);
        var characterList = JsonSerializer.Deserialize<List<Character>>(charactersFromFile);
        characterList?.ForEach(c => WriteLine($"Id: {c.Id} - Personaje: {c.Alias} ({c.Name}) - Del equipo {c.Team}"));
    }
}
