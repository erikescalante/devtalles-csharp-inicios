namespace HelloApp;

public static partial class Program
{
    private static void LinqSimpleQueries()
    {
        // Consultas Simples
        List<MarvelCharacter> characters = new List<MarvelCharacter>
        {
            new() { Name = "Peter Parker", Alias = "Spider-Man", Team = "Avengers" },
            new() { Name = "Tony Stark", Alias = "Iron Man", Team = "Avengers" },
            new() { Name = "Steve Rogers", Alias = "Captain America", Team = "Avengers" },
            new() { Name = "Natasha Romanoff", Alias = "Black Widow", Team = "Avengers" },
            new() { Name = "T'Challa", Alias = "Black Panther", Team = "Wakanda" },
            new() { Name = "Stephen Strange", Alias = "Doctor Strange", Team = "Defenders" }
        };
        // WriteLine("Personajes que pertenecen a los Avengers");

        var avengersQuery = 
            from character in characters 
            where character.Team == "Avengers" 
            select $"{character.Name} {character.Name}";    // <= Lista de strings, si quisiera de characters
                                                            // debería escribir 'select character';
        var avengersMethod = characters
                .Where(c => c.Team == "Avengers");
                // .Select(c => $"{c.Name} {c.Team}"); <= si quisiera solo obtener un string con nombre y equipo
        
        // foreach (string character in avengersQuery) WriteLine(character); 
        // foreach (MarvelCharacter character in avengersMethod) WriteLine($"{character.Name} {character.Team}");

        var uppercaseNamesQuery =
            from c in characters
            select c.Name?.ToUpperInvariant();

        var uppercaseNamesMethod = characters
            .Select(c => c.Name?.ToUpperInvariant());
        
        // WriteLine("Nombres de los personajes en mayúscula");
        // foreach (string? name in uppercaseNamesQuery) WriteLine(name);
        // foreach (string? name in uppercaseNamesMethod) WriteLine(name);

        var sortedQuery =
            from c in characters
            orderby c.Name ascending 
            select c.Name;

        var sortedMethod = characters
            .OrderByDescending(c => c.Name, StringComparer.InvariantCulture)
            .Select(c => c.Name);
        
        // WriteLine("Ordenar los nombres de manera descendente");
        // foreach (string? name in sortedQuery) WriteLine(name);
        // foreach (string? name in sortedMethod) WriteLine(name);

        var firstThreeQuery =
            (from character in characters
                select character).Take(3);

        var firstThreeMethod = characters
            .OrderBy(c => c.Name, StringComparer.InvariantCulture)
            .Take(3)
            .Select(c => c.Name);
        
        WriteLine("Obteniendo los primeros 3");
        // foreach (MarvelCharacter character in firstThreeQuery) WriteLine(character.Name);
        foreach (string? name in firstThreeMethod) WriteLine(name);
    }
}
class MarvelCharacter
{
    public string? Name { get; set; }
    public string? Alias { get; set; }
    public string? Team { get; set; }
}