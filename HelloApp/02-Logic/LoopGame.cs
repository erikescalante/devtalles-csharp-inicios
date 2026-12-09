namespace HelloApp;

public static partial class Program
{
    private static void LoopGame()
    {
        var counter = 0;
        
        WriteLine("Pulse cualquier tecla para aumentar el contador");
        WriteLine("Pulse ESC para salir ");
        Write(">> ");
        
        while (true)
        {
            ConsoleKey keyPressed = ReadKey(true).Key;
            if (keyPressed == ConsoleKey.Escape) break;
            counter++;
        }
        WriteLine($"\n\nHas pulsado teclas {counter} veces");        
        WriteLine("Programa terminado.");
    }
}