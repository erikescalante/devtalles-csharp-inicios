namespace HelloApp;

public static partial class Program
{
    private static void Conditionals()
    {
        var age = 19;
        
        // estructura IF 
        if(age >= 18) WriteLine("Eres mayor de edad");
        else WriteLine("Eres menor de edad");

        // IF ternario
        string message = age >= 18 ? "Eres mayor de edad" : "Eres menor de edad";
        WriteLine(message);

        var temperature = 30;
        
        // IF, ELSE IF
        if (temperature > 35) WriteLine("Hace mucho calor");
        else if (temperature >= 20) WriteLine("La temperatura es agradable");
        else WriteLine("Hace frío");
        
        // SWITCH
        var day = 3;

        switch (day)
        {
            case 1: WriteLine("Lunes"); break;
            case 2: WriteLine("Martes"); break;
            case 3: WriteLine("Miércoles"); break;
            default: WriteLine("Día inválido"); break;
        }
        
        // SWITCH con expresiones
        string dayMessage = day switch
        {
            1 => "Lunes",
            2 => "Martes",
            3 => "Miércoles",
            _ => "Día inválido"
        };
        WriteLine(dayMessage);

    }
}