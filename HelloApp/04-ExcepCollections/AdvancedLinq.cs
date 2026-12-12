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

        // Agrupar colecciones (GROUP BY)
        
        var teamsQuery =
            (from c in characters 
            group c by c.Team into team 
            select team);

        var teamMethod = characters.GroupBy(c => c.Team);
        
        foreach (var team in teamsQuery)
        { 
            // WriteLine($"Equipo: {team.Key}");
            // foreach(var character in team) WriteLine($" - {character.Name}");
        }
          
        //Unir colecciones (JOIN)
        var charactersWithAbilities =
            from c in characters
            join a in abilities on c.Id equals a.CharacterId
            select new { c.Alias, c.Name, a.Description };

        var charactersWithAbilitiesMethod =
            characters.Join(
                inner: abilities,
                outerKeySelector: c => c.Id,
                innerKeySelector: a => a.CharacterId,
                resultSelector: (c, a) => new
                {
                    Alias = c.Alias,
                    Name = c.Name,
                    Ability = a.Description
                }
                
            );
        
        // WriteLine("Personajes y sus habilidades:");
        // foreach(var c in charactersWithAbilities) WriteLine($"{c.Alias} ({c.Name}) - {c.Description}");
        // foreach(var c in charactersWithAbilitiesMethod) WriteLine($"{c.Alias} ({c.Name}) - {c.Ability}");

        int totalPower = statistics.Sum(s => s.Power);
        // WriteLine($"Poder total de todos los personajes: {totalPower}");

        var avengersPower =
            (from c in characters
            join s in statistics on c.Id equals s.CharacterId
            where c.Team == "Avengers"
            select s.Power).Average();
        
        // WriteLine($"Promedio de poder de los Avengers: {avengersPower:F2}");

        var abilitiesByCharacter =
            from c in characters
            join a in abilities on c.Id equals a.CharacterId
            group a by c.Alias
            into groupAbilities
            select new { Character = groupAbilities.Key, Count = groupAbilities.Count() };
        
        WriteLine("Cantidad de habilidades por personaje:");
        
        foreach(var character in abilitiesByCharacter) 
            WriteLine($"{character.Character}: {character.Count} habilidades");
    }
}
