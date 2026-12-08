// 🏆 Ejercicio:
// Pedir al usuario su fecha de nacimiento y calcular cuántos días faltan para su próximo cumpleaños.
// Consideraciones:
// - La fecha de nacimiento ingresada debe ser interpretada correctamente, 
//   asegurando que las comparaciones de fechas no sean afectadas por las horas.
// - Investigar acerca de `CultureInfo.InvariantCulture` para que no afecte la configuración regional del sistema.
// - Se debe manejar el caso en que el cumpleaños ya haya pasado en el año actual, 
//   sumando un año para calcular la fecha del próximo (opcional).

using System.Globalization;

namespace HelloApp;

public static partial class Program
{
    static void DaysUntilNextBirthday()
    {
        DateTime today = DateTime.Today;
        
        Console.Write("Introduce tu fecha de nacimiento (dd/mm/yyyy): ");
        bool isDateValue = DateTime.TryParseExact(
            Console.ReadLine(),
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dateOfBirth
        );
        
        while (!isDateValue || dateOfBirth.Date > today)
        {
            Console.Write("Entrada invalida. Por favor, vuelva a internarlo: ");
            isDateValue = DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth
            );
        }
        
        var nextBirthday = new DateTime(DateTime.Now.Year, dateOfBirth.Month, dateOfBirth.Day);
        bool passedBirthday = nextBirthday < today;
        
        if (passedBirthday) nextBirthday = nextBirthday.AddYears(1);
        TimeSpan daysRemaining = nextBirthday.Date - today.Date;

        if (passedBirthday) Console.WriteLine("Tu cumpleaños ya ha pasado");
        Console.WriteLine($"Faltan {daysRemaining.Days} días para tu próximo cumpleaños");
    }
}