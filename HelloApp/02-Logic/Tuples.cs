namespace HelloApp;

public static partial class Program
{
    private static void Tuples()
    {
        (int, string) myTuple = (42, "Hola");
        WriteLine($"Numero: {myTuple.Item1}, Texto: {myTuple.Item2}");

        (decimal Number, string Text) mySecondTuple = (99.9M, "Chau");
        WriteLine($"Numero: {mySecondTuple.Number}, Texto: {mySecondTuple.Text}");

        var operation = Operate(10, 20);
        Write(operation);
        WriteLine($" ... Suma: {operation.Sum}, Resta: {operation.Subtraction}");
        // (int sum, int subtraction) = Operate(25, 10);
        // WriteLine($" ... Suma: {sum}, Resta: {subtraction}");
    }

    private static (int Sum, int Subtraction) Operate(int a, int b) => (a + b, a - b);
}