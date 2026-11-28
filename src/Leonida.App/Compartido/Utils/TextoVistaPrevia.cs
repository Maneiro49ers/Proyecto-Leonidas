using System.Globalization;

namespace Leonida.App.Compartido.Utils;

/// <summary>
/// Recorta textos largos para mostrarlos en la GUI. Las líneas con Base64 pesan megabytes:
/// volcarlas enteras en un control congela la ventana (spec §4.1).
/// </summary>
public static class TextoVistaPrevia
{
    /// <summary>Hasta este largo una línea se muestra completa.</summary>
    public const int LargoMaximoLinea = 80;

    /// <summary>Caracteres que se conservan al recortar una línea.</summary>
    public const int LargoPrefijoLinea = 60;

    /// <summary>
    /// Vista previa de una línea del archivo. Si pasa de <see cref="LargoMaximoLinea"/> caracteres:
    /// <c>(101)[1]&lt;IMAGEN&gt;{iVBORw0KGgo...} [Longitud: 2,450,120 chars]</c>.
    /// </summary>
    public static string Linea(string linea)
    {
        if (linea.Length <= LargoMaximoLinea) return linea;

        string cierre = linea.EndsWith('}') ? "...}" : "...";
        string longitud = linea.Length.ToString("N0", CultureInfo.InvariantCulture);
        return linea.Substring(0, LargoPrefijoLinea) + cierre + " [Longitud: " + longitud + " chars]";
    }

    /// <summary>Recorta un texto a <paramref name="largo"/> caracteres agregando «...» si sobra.</summary>
    public static string Recortar(string texto, int largo = 40)
    {
        return texto.Length <= largo ? texto : texto.Substring(0, largo) + "...";
    }
}
