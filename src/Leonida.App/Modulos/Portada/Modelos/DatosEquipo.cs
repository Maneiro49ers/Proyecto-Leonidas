namespace Leonida.App.Modulos.Portada.Modelos;

/// <summary>Un integrante del equipo, tal como lo exige la portada (restricción 5).</summary>
/// <remarks>Clase y no <c>record</c>: el compilador genera el Equals de un record con EqualityComparer&lt;T&gt;,
/// que es de System.Collections.Generic.</remarks>
internal sealed class Integrante
{
    public string Nombre { get; }
    public string Apellido { get; }
    public string Cedula { get; }

    public Integrante(string nombre, string apellido, string cedula)
    {
        Nombre = nombre;
        Apellido = apellido;
        Cedula = cedula;
    }
}

/// <summary>Datos del equipo que muestra la portada. Completar con los datos reales.</summary>
internal static class DatosEquipo
{
    public const string Seccion = "5021";

    // Arreglo (no List<T>): las colecciones del framework están prohibidas.
    public static readonly Integrante[] Integrantes =
    {
        new("Juan", "Maneiro", "30910930"),
        new("Xavier", "Villarroel", "30998123"),
    };
}
