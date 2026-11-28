using System.Drawing;

namespace Leonida.App.Compartido.UI;

/// <summary>
/// Fuente única de colores y tipografía de la app («atardecer neón»). Ningún control escribe un color
/// ni una fuente a mano: cambiar algo aquí lo cambia en todas las pantallas.
/// Solo se usan fuentes que ya trae Windows (sin descargar ni instalar nada).
/// </summary>
internal static class Tema
{
    // ── Fondos y superficies (de más oscuro a más claro) ─────
    public static readonly Color FondoProfundo = Color.FromArgb(12, 6, 30);
    public static readonly Color Fondo = Color.FromArgb(20, 12, 44);
    public static readonly Color Superficie = Color.FromArgb(32, 20, 66);
    public static readonly Color SuperficieZebra = Color.FromArgb(38, 24, 76);
    public static readonly Color SuperficieAlta = Color.FromArgb(58, 34, 112);
    public static readonly Color Borde = Color.FromArgb(92, 58, 166);

    // ── Texto ────────────────────────────────────────────────
    public static readonly Color Texto = Color.FromArgb(246, 240, 255);
    public static readonly Color TextoSuave = Color.FromArgb(176, 160, 220);

    // ── Acentos neón ─────────────────────────────────────────
    public static readonly Color Rosa = Color.FromArgb(255, 46, 147);
    public static readonly Color Naranja = Color.FromArgb(255, 138, 61);
    public static readonly Color Amarillo = Color.FromArgb(255, 214, 64);
    public static readonly Color Cian = Color.FromArgb(41, 230, 255);
    public static readonly Color Morado = Color.FromArgb(150, 96, 255);

    // ── Roles ────────────────────────────────────────────────
    public static readonly Color Primario = Rosa;
    public static readonly Color Exito = Color.FromArgb(46, 230, 166);
    public static readonly Color Peligro = Color.FromArgb(255, 70, 90);   // DESTRUIR
    public static readonly Color Advertencia = Amarillo;                  // INVERTIR (jammer)

    // ── Tipografía (el orden importa: las fuentes usan las familias) ──
    public static readonly FontFamily FamiliaTitulo = Buscar("Impact", "Arial Black", "Bahnschrift", "Segoe UI");
    public static readonly FontFamily FamiliaTexto = Buscar("Bahnschrift", "Segoe UI");
    public static readonly FontFamily FamiliaMono = Buscar("Consolas", "Courier New");

    public static readonly Font FuenteBase = Crear(FamiliaTexto, 10f);
    public static readonly Font FuenteNegrita = Crear(FamiliaTexto, 10f, FontStyle.Bold);
    public static readonly Font FuenteLectura = Crear(FamiliaTexto, 13f);
    public static readonly Font FuenteSeccion = Crear(FamiliaTitulo, 13f);
    public static readonly Font FuenteTitulo = Crear(FamiliaTitulo, 20f);
    public static readonly Font FuenteMono = Crear(FamiliaMono, 9.5f);

    /// <summary>Crea una fuente; si la familia no trae ese estilo (p. ej. Impact en negrita) usa el normal.</summary>
    public static Font Crear(FontFamily familia, float tamaño, FontStyle estilo = FontStyle.Regular)
    {
        if (!familia.IsStyleAvailable(estilo)) estilo = FontStyle.Regular;
        return new Font(familia, tamaño, estilo);
    }

    /// <summary>Primera familia instalada de la lista; si no hay ninguna, la fuente por defecto del sistema.</summary>
    private static FontFamily Buscar(params string[] nombres)
    {
        FontFamily[] instaladas = FontFamily.Families;
        for (int n = 0; n < nombres.Length; n++)
            for (int i = 0; i < instaladas.Length; i++)
                if (instaladas[i].Name == nombres[n]) return instaladas[i];
        return SystemFonts.DefaultFont.FontFamily;
    }
}
