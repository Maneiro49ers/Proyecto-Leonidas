using System.Drawing;
using Leonida.App.Compartido.Dominio;

namespace Leonida.App.Compartido.UI;

/// <summary>Color de acento de cada operación, para reconocerlas de un vistazo en las listas.</summary>
internal static class ColorOperacion
{
    /// <summary>Color de la operación que aparece en la línea, o un color con alfa 0 si no hay ninguna.</summary>
    public static Color De(string linea)
    {
        if (Contiene(linea, Operaciones.Destruir)) return Tema.Peligro;
        if (Contiene(linea, Operaciones.Invertir)) return Tema.Amarillo;
        if (Contiene(linea, Operaciones.Audio)) return Tema.Cian;
        if (Contiene(linea, Operaciones.Imagen)) return Tema.Rosa;
        if (Contiene(linea, Operaciones.Texto)) return Tema.Morado;
        return Color.Empty;
    }

    /// <summary>Reconoce «&lt;OPERACION&gt;» (líneas de registro) y « OPERACION →» (bitácora de turnos).</summary>
    private static bool Contiene(string linea, string operacion)
    {
        return linea.Contains("<" + operacion + ">") || linea.Contains(" " + operacion + " →");
    }
}
