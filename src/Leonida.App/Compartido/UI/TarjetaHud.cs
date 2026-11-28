using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace Leonida.App.Compartido.UI;

/// <summary>Panel tipo HUD: esquinas cortadas, borde violeta y una línea de acento neón arriba.</summary>
internal sealed class TarjetaHud : Panel
{
    private Color acento = Tema.Cian;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Acento
    {
        get => acento;
        set { acento = value; Invalidate(); }
    }

    public TarjetaHud()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        BackColor = Color.Transparent; // las esquinas cortadas dejan ver lo que haya detrás
        Padding = new Padding(12);
        Margin = new Padding(6);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 24 || Height < 24) return;

        Graphics g = e.Graphics;
        Pintura.Calidad(g);

        var area = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath forma = Pintura.EsquinasCortadas(area, 12f);
        using (var relleno = new SolidBrush(Tema.Superficie)) g.FillPath(relleno, forma);
        using (var borde = new Pen(Tema.Borde, 1f)) g.DrawPath(borde, forma);

        var linea = new RectangleF(16f, 0.5f, Math.Max(10f, Width - 32f), 3f);
        using var degradado = new LinearGradientBrush(linea, acento, Color.FromArgb(0, acento), LinearGradientMode.Horizontal);
        g.FillRectangle(degradado, linea);
    }
}
