using System.Globalization;

namespace EjercicioIntegrador;

public class GestorSubscripciones
{
    // Properties
    private Dictionary<int, Usuario> _usuarios = [];
    private HashSet<string> _correosRegistrados = [];
    private List<Subscripcion> _subscripciones = [];
    
    //Methods
    public void ImportarSubscripcionesDesdeCvs(IEnumerable<string> lineasCsv)
    {
        // Cada línea tiene el formato: "Id;UsuarioId;Plan;Monto;Moneda;FechaInicio;FechaCancelacion"
        foreach (string l in lineasCsv)
        {
            List<string> subs = [.. l.Split(";")];
            Subscripcion newSub = new(
                Id: int.Parse(subs[0]),
                UsuarioId: int.Parse(subs[1]),
                Plan: subs[2],
                PrecioMensual: new MontoMonetario(
                    Valor: decimal.Parse(subs[3], CultureInfo.InvariantCulture),
                    Moneda: subs[4]),
                FechaInicio: DateOnly.ParseExact(subs[5], "yyyy-MM-dd"),
                FechaCancelacion: string.IsNullOrWhiteSpace(subs[6])
                    ? null
                    : DateOnly.ParseExact(subs[6], "yyyy-MM-dd")
            );
            _subscripciones.Add(newSub);
        }
    }
}