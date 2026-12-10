namespace HelloApp;

public static partial class Program
{
    private static void AbstractClassExample()
    {
        HomeAppliance myWasher = new WashingMachine { Brand = "Samsung" };
        HomeAppliance myMicrowave = new Microwave { Brand = "DG" };
        myWasher.ShowBrand();
        myWasher.TurnOn();
        myMicrowave.ShowBrand();
        myMicrowave.TurnOn();
    }
}

public abstract class HomeAppliance
{
    // Properties
    public string? Brand { get; set; }

    public abstract void TurnOn();

    public void ShowBrand() => WriteLine($"La marca del electrodoméstico es {Brand}");
}

public class WashingMachine : HomeAppliance
{
    public override void TurnOn() => WriteLine("La lavadora ha iniciado el ciclo de lavado");
}


public class Microwave : HomeAppliance
{
    public override void TurnOn() => WriteLine("El microondas está calentando la comida");
}