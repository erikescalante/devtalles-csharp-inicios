namespace EjercicioIntegrador;

public readonly record struct MontoMonetario(decimal Valor, string Moneda)
{
    public decimal Valor { get; } = Valor >= 0
        ? Valor
        : throw new ArgumentOutOfRangeException(
            nameof(Valor), 
            "El valor no puede ser negativo"
            );

    public string Moneda { get; } = !string.IsNullOrWhiteSpace(Moneda)
        ? Moneda
        : throw new ArgumentException("La moneda es obligatoria", nameof(Moneda));
}