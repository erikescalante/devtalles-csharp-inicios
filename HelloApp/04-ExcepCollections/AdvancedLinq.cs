namespace AdvancedLinq;

public class Character
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Alias { get; set; }
    public string? Team { get; set; }
}

public class Ability
{
    public int CharacterId { get; set; }
    public string? Description { get; set; }
}

public class Statistic
{
    public int CharacterId { get; set; }
    public int Power { get; set; }
}

public static class Program
{
    public static void AdvancedLinq()
    {
        List<Character> characters =
        [
          new() { Id = 1, Name = "Peter Parker", Alias = "Spider-Man", Team = "Avengers" },
          new() { Id = 2, Name = "Tony Stark", Alias = "Iron Man", Team = "Avengers" },
          new() { Id = 3, Name = "Steve Rogers", Alias = "Capitán América", Team = "Avengers" },
          new() { Id = 4, Name = "T'Challa", Alias = "Black Panther", Team = "Wakanda" },
          new() { Id = 5, Name = "Stephen Strange", Alias = "Doctor Strange", Team = "Defenders" }
        ];

      List<Ability> abilities =
        [
            new() { CharacterId = 1, Description = "Sentido arácnido" },
            new() { CharacterId = 1, Description = "Trepar paredes" },
            new() { CharacterId = 2, Description = "Inteligencia y armadura de alta tecnología" },
            new() { CharacterId = 3, Description = "Super fuerza" },
            new() { CharacterId = 4, Description = "Reflejos aumentados" },
            new() { CharacterId = 5, Description = "Magia y hechicería" }
        ];
      
        List<Statistic> statistics =
        [
            new() { CharacterId = 1, Power = 85 },
            new() { CharacterId = 2, Power = 90 },
            new() { CharacterId = 3, Power = 88 },
            new() { CharacterId = 4, Power = 80 },
            new() { CharacterId = 5, Power = 95 }
        ];

        var teamsQuery =
            (from c in characters 
            group c by c.Team into team 
            select team);

        var teamMethod = characters.GroupBy(c => c.Team);
        
        foreach (var team in teamsQuery)
        { 
            WriteLine($"Equipo: {team.Key}");
            foreach(var character in team) WriteLine($" - {character.Name}");
        }
          


        // WriteLine("Personajes y sus habilidades:");

        // WriteLine($"Poder total de todos los personajes: {totalPower}");
        // WriteLine($"Promedio de poder de los Avengers: {avengersPower:F2}");
        // WriteLine("Cantidad de habilidades por personaje:");
    }
}
