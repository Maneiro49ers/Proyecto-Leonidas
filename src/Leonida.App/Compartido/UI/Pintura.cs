using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Leonida.App.Compartido.UI;

/// <summary>Ayudas de dibujo GDI+ compartidas por los controles propios.</summary>
internal static class Pintura
{
    public static void Calidad(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    }

    /// <summary>Mezcla dos colores: t = 0 devuelve <paramref name="a"/>, t = 1 devuelve <paramref name="b"/>.</summary>
    public static Color Mezclar(Color a, Color b, float t)
    {
        return Color.FromArgb(
            (int)(a.A + (b.A - a.A) * t),
            (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t),
            (int)(a.B + (b.B - a.B) * t));
    }

    /// <summary>Rectángulo inclinado hacia la derecha (forma de los botones y pestañas).</summary>
    public static GraphicsPath Paralelogramo(RectangleF r, float inclinacion)
    {
        var camino = new GraphicsPath();
        camino.AddPolygon(new[]
        {
            new PointF(r.Left + inclinacion, r.Top),
            new PointF(r.Right, r.Top),
            new PointF(r.Right - inclinacion, r.Bottom),
            new PointF(r.Left, r.Bottom),
        });
        return camino;
    }

    /// <summary>Rectángulo con las esquinas superior izquierda e inferior derecha cortadas en diagonal (paneles HUD).</summary>
    public static GraphicsPath EsquinasCortadas(RectangleF r, float corte)
    {
        var camino = new GraphicsPath();
        camino.AddPolygon(new[]
        {
            new PointF(r.Left + corte, r.Top),
            new PointF(r.Right, r.Top),
            new PointF(r.Right, r.Bottom - corte),
            new PointF(r.Right - corte, r.Bottom),
            new PointF(r.Left, r.Bottom),
            new PointF(r.Left, r.Top + corte),
        });
        return camino;
    }

    /// <summary>Tamaño que ocupará un texto de <paramref name="tamañoPx"/> píxeles de alto.</summary>
    public static SizeF Medir(Graphics g, string texto, FontFamily familia, float tamañoPx)
    {
        using var fuente = new Font(familia, tamañoPx, FontStyle.Regular, GraphicsUnit.Pixel);
        return g.MeasureString(texto, fuente, int.MaxValue, StringFormat.GenericTypographic);
    }

    /// <summary>
    /// Texto relleno con contorno, como un letrero. Si <paramref name="inclinar"/> es true se inclina
    /// a mano (las fuentes de titular suelen no traer cursiva).
    /// </summary>
    public static void TextoContorno(Graphics g, string texto, FontFamily familia, float tamañoPx, PointF origen,
        Brush relleno, Color contorno, float grosor, bool inclinar = false)
    {
        using var camino = new GraphicsPath();
        camino.AddString(texto, familia, (int)FontStyle.Regular, tamañoPx, origen, StringFormat.GenericTypographic);
        if (inclinar)
        {
            using var sesgo = new Matrix(1f, 0f, -0.2f, 1f, 0.2f * (origen.Y + tamañoPx * 0.5f), 0f);
            camino.Transform(sesgo);
        }
        if (contorno.A > 0 && grosor > 0.2f)
        {
            using var lapiz = new Pen(contorno, grosor) { LineJoin = LineJoin.Round };
            g.DrawPath(lapiz, camino);
        }
        g.FillPath(relleno, camino);
    }
}
