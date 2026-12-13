namespace EjercicioIntegrador;

public record Subscripcion(
    int Id,
    int UsuarioId,
    string Plan,
    MontoMonetario PrecioMensual,
    DateOnly FechaInicio,
    DateOnly? FechaCancelacion) : IIdentificable
{
    public bool EstaActiva => FechaCancelacion is null 
                               || FechaCancelacion > DateOnly.FromDateTime(DateTime.Today);
}