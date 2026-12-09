namespace HelloApp;

public static partial class Program
{
    private static void AnonymousFunctions()
    {
        WriteLine(square(5));
        WriteLine(lambdaSquare(10));
        List<int> numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        var evenNumbers = numbers.Where(n => n % 2 == 0);

        foreach (int n in evenNumbers)
            WriteLine(n);
    }

    private static Func<int, int> square = delegate(int number)
    {
        return number * number;
    };

    private static Func<int, int> lambdaSquare = number => number * number;
}