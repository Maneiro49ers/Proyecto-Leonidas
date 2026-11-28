using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace Leonida.App.Compartido.UI;

internal enum EstiloBoton
{
    /// <summary>Acción principal: degradado rosa → naranja.</summary>
    Principal,
    /// <summary>Acción secundaria: panel oscuro con borde cian.</summary>
    Normal,
    /// <summary>Acción destructiva: rojo.</summary>
    Peligro,
}

/// <summary>
/// Botón inclinado con brillo neón. Sigue siendo un <see cref="Button"/> (teclado, foco, accesibilidad);
/// solo cambia cómo se dibuja.
/// </summary>
internal sealed class BotonNeon : Button
{
    private const float Inclinacion = 10f;

    private bool encima;
    private bool presionado;
    private bool marca;
    private EstiloBoton estilo = EstiloBoton.Normal;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EstiloBoton Estilo
    {
        get => estilo;
        set { estilo = value; Invalidate(); }
    }

    /// <summary>Muestra una marca ✓ (fase completada). Requiere <see cref="ReservarMarca"/> para dejarle espacio.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Marca
    {
        get => marca;
        set { marca = value; Invalidate(); }
    }

    /// <summary>Deja siempre espacio a la izquierda para la marca ✓.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReservarMarca { get; set; }

    public BotonNeon()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Tema.FuenteNegrita;
        Cursor = Cursors.Hand;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Margin = new Padding(0, 0, 10, 0);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size texto = TextRenderer.MeasureText(Text.ToUpperInvariant(), Font,
            new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        int ancho = texto.Width + 48 + (ReservarMarca ? 22 : 0);
        return new Size(ancho, texto.Height + 18);
    }

    protected override void OnMouseEnter(EventArgs e) { encima = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { encima = false; presionado = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left) { presionado = true; Invalidate(); }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        presionado = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        ButtonRenderer.DrawParentBackground(g, ClientRectangle, this);
        if (Width < 12 || Height < 12) return;
        Pintura.Calidad(g);

        Color colorA, colorB, borde, letra;
        if (!Enabled)
        {
            colorA = colorB = Tema.Superficie;
            borde = Tema.Borde;
            letra = Tema.TextoSuave;
        }
        else if (estilo == EstiloBoton.Principal)
        {
            colorA = Tema.Rosa;
            colorB = Tema.Naranja;
            borde = Pintura.Mezclar(Tema.Naranja, Color.White, 0.35f);
            letra = Tema.FondoProfundo;
        }
        else if (estilo == EstiloBoton.Peligro)
        {
            colorA = Color.FromArgb(96, 16, 42);
            colorB = Color.FromArgb(62, 10, 30);
            borde = Tema.Peligro;
            letra = Tema.Texto;
        }
        else
        {
            colorA = Tema.SuperficieAlta;
            colorB = Tema.Superficie;
            borde = Tema.Cian;
            letra = Tema.Texto;
        }

        if (Enabled && encima)
        {
            colorA = Pintura.Mezclar(colorA, Color.White, 0.18f);
            colorB = Pintura.Mezclar(colorB, Color.White, 0.18f);
        }

        var area = new RectangleF(3, 3, Width - 7, Height - 7);
        if (presionado) area.Offset(0, 1);
        using GraphicsPath forma = Pintura.Paralelogramo(area, Inclinacion);

        if (Enabled && encima)
        {
            using var halo = new Pen(Color.FromArgb(95, borde), 6f) { LineJoin = LineJoin.Round };
            g.DrawPath(halo, forma);
        }

        using (var relleno = new LinearGradientBrush(area, colorA, colorB, LinearGradientMode.Horizontal))
            g.FillPath(relleno, forma);
        using (var contorno = new Pen(borde, 1.6f) { LineJoin = LineJoin.Round })
            g.DrawPath(contorno, forma);

        if (Focused && ShowFocusCues && Enabled)
        {
            using GraphicsPath interior = Pintura.Paralelogramo(RectangleF.Inflate(area, -5f, -4f), Inclinacion - 2f);
            using var punteado = new Pen(letra) { DashStyle = DashStyle.Dot };
            g.DrawPath(punteado, interior);
        }

        var zonaTexto = Rectangle.Round(area);
        if (ReservarMarca) zonaTexto = new Rectangle(zonaTexto.Left + 22, zonaTexto.Top, zonaTexto.Width - 22, zonaTexto.Height);
        TextRenderer.DrawText(g, Text.ToUpperInvariant(), Font, zonaTexto, letra,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

        if (marca && Enabled)
        {
            TextRenderer.DrawText(g, "✓", Font, new Rectangle((int)area.Left + 16, (int)area.Top, 22, (int)area.Height),
                estilo == EstiloBoton.Principal ? Tema.FondoProfundo : Tema.Exito,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }
}
