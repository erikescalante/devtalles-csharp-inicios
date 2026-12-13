namespace EjercicioIntegrador;

public static class Reportes
{
    public static List<UsuarioReporte> SubsActivas(List<Subscripcion> subs, List<Usuario> users)
    {
        IEnumerable<Subscripcion> subsActivas = subs.Where(s => s.EstaActiva);

        IEnumerable<UsuarioReporte> listaReporte = subsActivas.Join(
                inner: users,
                outerKeySelector: s => s.UsuarioId,
                innerKeySelector: u => u.Id,
                resultSelector: (s, u) => 
                    new UsuarioReporte(u.Name, u.Email, u.CodigoPais, s.Plan, s.PrecioMensual)
            );
        return [..listaReporte];
    }

    // public static IEnumerable<(string Plan, int CantidadSubs)> SubsPorPlan(List<Subscripcion> subs)
    // {
    //     return subs.GroupBy(
    //             s => s.Plan
    //         ).Select(group => new {Plan = group.Key, CantidadSubs = group.Count()});
    // }
    // Continuar...

    // public static string PaisMayorFacturacion(List<Subscripcion> subs, List<Usuario> users)
    // {
    //     List<UsuarioReporte> subsActivas = SubsActivas(subs, users);
    //
    //     var paisMayorFacturacion = subsActivas
    //         .GroupBy(s => s.Pais)
    // }
}

public record UsuarioReporte(string NombreUsuario, string Email, string Pais, string Plan, MontoMonetario MontoMensual);
