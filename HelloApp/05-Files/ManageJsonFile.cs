using System.Text.Json;

namespace ManageJsonFile;

public class Character
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Alias { get; set; }
    public string? Team { get; set; }

    public override string ToString() => $"Id: {Id} - Personaje: {Alias} ({Name}) - Del equipo {Team}";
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

        
        /***Serialización: Crea una cadena de texto (en formato Json, pero como cadena) a partir de la lista de Characters (objetos propiamente dichos) de arriba***/
        string characterJson = JsonSerializer.Serialize(characters, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        
        /****Creamos el archivo .json con los documentos de characters*****/
        File.WriteAllText(path: filePath, contents: characterJson);
        
        /***Deserialización: Hacemos una lista de Characters desde el archivo Json creado previamente***/
        
        // Primero, leo el archivo Json y lo paso a string
        string charactersFromFile = File.ReadAllText(filePath);
        
        // Segundo, a partir del string, hago la deserialización para pasar a una lista de Objetos 
        List<Character> characterList = 
            JsonSerializer.Deserialize<List<Character>>(charactersFromFile) ?? [];
        
        characterList.ForEach(WriteLine);
    }
}
