namespace HelloApp;

public static partial class Program
{
    private static string? amount;
    private static void HandleException()
    {
        try
        {
            Write("Ingrese un monto: ");
            amount = ReadLine()?.Trim();

            if (string.IsNullOrEmpty(amount)) return;
            // decimal amountValue = decimal.Parse(amount);
            WriteLine(
                decimal.TryParse(amount, out decimal amountValue)
                    ? $"El monto que introdujiste es el siguiente: {amountValue:C}"
                    : "No se pudo convertir el texto a número"
            );

            ValidateAge(16);
        }
        catch (DivideByZeroException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            WriteLine("Error: División por cero.");
        }
        catch (FormatException) when (amount?.Contains('$') == true)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            WriteLine("No es necesario utilizar '$'");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            WriteLine(ex.Message);
        }
        finally
        {
            Console.ResetColor();
            WriteLine("Esto siempre se ejecutará");
        }
    }

    private static void ValidateAge(int age)
    {
        if(age < 18) throw new ArgumentException("La edad debe ser mayor a dieciocho");
    }
}