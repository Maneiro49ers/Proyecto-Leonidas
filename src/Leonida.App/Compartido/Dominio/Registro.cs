using Leonida.App.Compartido.Utils;

namespace Leonida.App.Compartido.Dominio;

/// <summary>
/// Trama codificada de una línea de <c>transmisiones.txt</c> (spec §3.5):
/// <c>(Id)[Canal]&lt;Operacion&gt;{Payload}</c>.
/// </summary>
public class Registro
{
    /// <summary>Identificador único, extraído de <c>()</c>.</summary>
    public int Id { get; }

    /// <summary>Canal de frecuencia (1, 2 o 3), extraído de <c>[]</c>.</summary>
    public int Canal { get; }

    /// <summary>Tipo de contenido (ver <see cref="Operaciones"/>), extraído de <c>&lt;&gt;</c>.</summary>
    public string Operacion { get; }

    /// <summary>Datos codificados (Base64 o texto invertido), extraídos de <c>{}</c>.</summary>
    public string Payload { get; }

    public Registro(int id, int canal, string operacion, string payload)
    {
        Id = id;
        Canal = canal;
        Operacion = operacion;
        Payload = payload;
    }

    /// <summary>Forma corta para las listas de la GUI: el payload se recorta para no congelar la vista.</summary>
    public override string ToString()
    {
        return $"({Id})[{Canal}]<{Operacion}>{{{TextoVistaPrevia.Recortar(Payload)}}}";
    }
}
