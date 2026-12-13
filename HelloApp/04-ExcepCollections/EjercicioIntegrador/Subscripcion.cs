namespace EjercicioIntegrador;

public record Subscripcion(
    int Id,
    int UsuarioId,
    string Plan,
    MontoMonetario PrecioMensual,
    DateOnly FechaInicio,
    DateOnly? FechaCancelacion) : IIdentificable
{
    private bool EstaActiva => FechaCancelacion is null 
                               || FechaCancelacion > DateOnly.FromDateTime(DateTime.Today);
}