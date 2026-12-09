using System.Globalization;
namespace HelloApp;

public static partial class Program
{
    private static void ConvertToDateTime()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");

        var friendsQuantity = 101;
        var cost = 25.50M;
        DateOnly birthday = DateOnly.Parse("2 Marzo 2027");
        WriteLine($"Tengo {friendsQuantity} amigos para invitar a mi cumpleaños");
        WriteLine($"La celebración de mi cumpleaños será el {birthday}");
        WriteLine($"En formato largo: {birthday:D}");
        WriteLine($"El costo de la entrada será: {cost:C}");
    }
}