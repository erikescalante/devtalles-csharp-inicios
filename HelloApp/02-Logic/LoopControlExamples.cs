namespace HelloApp;

public static partial class Program
{
    private static void LoopControlExamples()
    {
        for (var i = 0; i <= 10; i++)
        {
            if (i == 5) break;
            // WriteLine(i);
        }
        
        for (var i = 0; i <= 10; i++)
        {
            if (i is 5 or 7) continue;
            // WriteLine(i);
        }
        
        for (var i = 0; i <= 10; i++)
        {
            // if (i == 3) return;
            // WriteLine(i);
        }
        
        // BUCLES INFINITOS
        //while(true) WriteLine("Esto siempre se ejecutará");

        for (;;) WriteLine("Esto también siempre se ejecutará");
    }
    
}