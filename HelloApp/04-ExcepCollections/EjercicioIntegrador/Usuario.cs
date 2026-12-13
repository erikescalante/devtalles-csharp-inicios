namespace EjercicioIntegrador;

public class Usuario(int id, string name, string email, string codigoPais): IIdentificable
{
    public int Id { get; } = id;
    public string Name { get; set; } = name;
    public DateOnly FechaRegistro { get; } = DateOnly.FromDateTime(DateTime.Today);
    public string Email { get; set; } = email;
    public string CodigoPais
    {
        get;
        set
        {
            value = value.Trim().ToUpperInvariant();
            if (value.Length > 2) throw new ArgumentException("Código de país inválido", nameof(value));
            field = value;
        }
    } = codigoPais;
}