using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Leonida.App.Compartido.UI;

namespace Leonida.App.Aplicacion;

/// <summary>
/// Franja superior de la app: título tipo letrero con degradado, una línea neón abajo y el botón
/// «Volver a la portada» a la derecha.
/// </summary>
internal sealed class EncabezadoApp : Control
{
    private const int MargenDerecho = 18;

    private readonly BotonNeon botonVolver = Controles.Boton("← Volver a la portada");

    /// <summary>Se dispara al pulsar «Volver a la portada».</summary>
    public event Action? VolverSolicitado;

    public EncabezadoApp()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Top;
        Height = 66;
        TabStop = false;

        botonVolver.Margin = new Padding(0);
        botonVolver.Click += (_, _) => VolverSolicitado?.Invoke();
        Controls.Add(botonVolver);
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        botonVolver.Location = new Point(
            Math.Max(0, Width - botonVolver.Width - MargenDerecho),
            Math.Max(0, (Height - 3 - botonVolver.Height) / 2));
    }

    /// <summary>El fondo se dibuja aquí (y no en OnPaint) para que el botón hijo lo tome como fondo.</summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        if (Width < 40 || Height < 20) return;

        using (var fondo = new LinearGradientBrush(ClientRectangle, Tema.FondoProfundo, Color.FromArgb(58, 18, 98), LinearGradientMode.Horizontal))
            g.FillRectangle(fondo, ClientRectangle);

        var franja = new Rectangle(0, Height - 3, Width, 3);
        using var linea = new LinearGradientBrush(franja, Tema.Rosa, Tema.Amarillo, LinearGradientMode.Horizontal);
        g.FillRectangle(linea, franja);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        if (Width < 40 || Height < 20) return;
        Pintura.Calidad(g);

        const string titulo = "CIBERINTELIGENCIA";
        const float tam = 38f;
        var origen = new PointF(20f, 7f);
        SizeF medida = Pintura.Medir(g, titulo, Tema.FamiliaTitulo, tam);
        using (var relleno = new LinearGradientBrush(new RectangleF(origen, medida), Tema.Amarillo, Tema.Rosa, LinearGradientMode.Vertical))
            Pintura.TextoContorno(g, titulo, Tema.FamiliaTitulo, tam, origen, relleno, Tema.FondoProfundo, 3.5f, true);

        const string anio = "2026";
        var origenAnio = new PointF(origen.X + medida.Width + 18f, origen.Y);
        SizeF medidaAnio = Pintura.Medir(g, anio, Tema.FamiliaTitulo, tam);
        using (var relleno = new LinearGradientBrush(new RectangleF(origenAnio, medidaAnio), Tema.Cian, Tema.Morado, LinearGradientMode.Vertical))
            Pintura.TextoContorno(g, anio, Tema.FamiliaTitulo, tam, origenAnio, relleno, Tema.FondoProfundo, 3.5f, true);

        // El subtítulo va a la izquierda del botón, y solo si cabe sin pisar el título.
        int derecha = botonVolver.Left - 22;
        int izquierda = (int)(origenAnio.X + medidaAnio.Width + 24f);
        if (derecha - izquierda > 260)
            TextRenderer.DrawText(g, "PROYECTO 1  ·  ESTRUCTURAS DE DATOS III", Tema.FuenteNegrita,
                new Rectangle(izquierda, 0, derecha - izquierda, Height - 3), Tema.TextoSuave,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}
