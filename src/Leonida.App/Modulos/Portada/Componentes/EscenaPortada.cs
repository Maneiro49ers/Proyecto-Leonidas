using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Leonida.App.Compartido.UI;

namespace Leonida.App.Modulos.Portada.Componentes;

/// <summary>
/// Fondo ilustrado de la portada, dibujado por código (nada de archivos): cielo de atardecer, sol con franjas,
/// ciudad, palmeras, suelo con rejilla y el título. Se dibuja una sola vez por tamaño en un bitmap en caché.
/// Los controles hijos (tarjeta del equipo y botones) se apilan centrados en la parte baja.
/// </summary>
internal sealed class EscenaPortada : Panel
{
    private const int Separacion = 12;
    private Bitmap? fondo;

    public EscenaPortada()
    {
        DoubleBuffered = true;
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Reconstruir();
        ColocarContenido();
        Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        ColocarContenido();
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control != null) e.Control.SizeChanged += (_, _) => ColocarContenido();
        ColocarContenido();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (fondo != null) e.Graphics.DrawImageUnscaled(fondo, 0, 0);
        else base.OnPaintBackground(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) fondo?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Apila los hijos centrados, pegados abajo, con una separación fija.</summary>
    private void ColocarContenido()
    {
        int n = Controls.Count;
        if (n == 0) return;

        int alto = Separacion * (n - 1);
        for (int i = 0; i < n; i++) alto += Controls[i].Height;

        int y = Math.Max(0, Height - alto - 26);
        for (int i = 0; i < n; i++)
        {
            Control c = Controls[i];
            c.Location = new Point(Math.Max(0, (Width - c.Width) / 2), y);
            y += c.Height + Separacion;
        }
    }

    private void Reconstruir()
    {
        fondo?.Dispose();
        fondo = null;
        if (Width < 16 || Height < 16) return;

        var bitmap = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(bitmap)) Dibujar(g, Width, Height);
        fondo = bitmap;
    }

    // ── Dibujo ───────────────────────────────────────────────

    private static void Dibujar(Graphics g, int ancho, int alto)
    {
        Pintura.Calidad(g);
        float w = ancho, h = alto;
        float horizonte = h * 0.60f;

        DibujarCielo(g, w, horizonte);
        DibujarEstrellas(g, w, horizonte);
        DibujarSol(g, w, horizonte);
        DibujarCiudad(g, w, horizonte);
        DibujarSuelo(g, w, h, horizonte);
        DibujarPalmera(g, w * 0.09f, h * 0.80f, h * 0.60f, w * 0.03f, false);
        DibujarPalmera(g, w * 0.91f, h * 0.80f, h * 0.55f, w * 0.03f, true);
        DibujarTitulo(g, w, h);
    }

    private static void DibujarCielo(Graphics g, float w, float horizonte)
    {
        var rect = new RectangleF(0, 0, w, horizonte + 1);
        using var pincel = new LinearGradientBrush(rect, Tema.FondoProfundo, Tema.Naranja, LinearGradientMode.Vertical);
        pincel.InterpolationColors = new ColorBlend
        {
            Positions = new[] { 0f, 0.40f, 0.72f, 1f },
            Colors = new[]
            {
                Color.FromArgb(12, 6, 34),
                Color.FromArgb(70, 18, 110),
                Tema.Rosa,
                Color.FromArgb(255, 160, 70),
            },
        };
        g.FillRectangle(pincel, rect);
    }

    private static void DibujarEstrellas(Graphics g, float w, float horizonte)
    {
        var azar = new Random(7);
        for (int i = 0; i < 80; i++)
        {
            float x = (float)azar.NextDouble() * w;
            float y = (float)azar.NextDouble() * horizonte * 0.5f;
            float tam = 1f + (float)azar.NextDouble() * 1.6f;
            int opacidad = 70 + azar.Next(150);
            using var pincel = new SolidBrush(Color.FromArgb(opacidad, 255, 255, 255));
            g.FillEllipse(pincel, x, y, tam, tam);
        }
    }

    private static void DibujarSol(Graphics g, float w, float horizonte)
    {
        float radio = Math.Min(w * 0.20f, horizonte * 0.30f);
        float cx = w / 2f;
        float cy = horizonte - radio * 0.30f;

        // Halo
        using (var camino = new GraphicsPath())
        {
            camino.AddEllipse(cx - radio * 2.2f, cy - radio * 2.2f, radio * 4.4f, radio * 4.4f);
            using var halo = new PathGradientBrush(camino)
            {
                CenterColor = Color.FromArgb(120, 255, 90, 150),
                SurroundColors = new[] { Color.FromArgb(0, 255, 90, 150) },
            };
            g.FillPath(halo, camino);
        }

        // Disco con franjas: se dibuja aparte y las franjas se «recortan» a transparente.
        int d = (int)(radio * 2f);
        using var sol = new Bitmap(d, d, PixelFormat.Format32bppArgb);
        using (Graphics gs = Graphics.FromImage(sol))
        {
            Pintura.Calidad(gs);
            using (var disco = new LinearGradientBrush(new RectangleF(0, 0, d, d), Color.FromArgb(255, 232, 90), Tema.Rosa, LinearGradientMode.Vertical))
                gs.FillEllipse(disco, 0, 0, d - 1, d - 1);

            gs.CompositingMode = CompositingMode.SourceCopy;
            for (int k = 0; k < 7; k++)
            {
                float y = d * (0.50f + k * 0.07f);
                float grosor = d * (0.012f + k * 0.0105f);
                gs.FillRectangle(Brushes.Transparent, 0, y, d, grosor);
            }
        }
        g.DrawImageUnscaled(sol, (int)(cx - radio), (int)(cy - radio));
    }

    private static void DibujarCiudad(Graphics g, float w, float horizonte)
    {
        var azar = new Random(21);
        using var edificio = new SolidBrush(Color.FromArgb(16, 8, 40));
        float x = -4f;
        while (x < w)
        {
            float bw = w * (0.018f + (float)azar.NextDouble() * 0.03f);
            bool centro = x > w * 0.38f && x < w * 0.62f;      // más bajos al centro para dejar ver el sol
            float bh = horizonte * (0.05f + (float)azar.NextDouble() * (centro ? 0.08f : 0.24f));
            g.FillRectangle(edificio, x, horizonte - bh, bw, bh + 2f);

            for (float wy = horizonte - bh + 6f; wy < horizonte - 6f; wy += 9f)
            {
                for (float wx = x + 4f; wx < x + bw - 5f; wx += 8f)
                {
                    if (azar.NextDouble() >= 0.22) continue;
                    Color luz = azar.NextDouble() < 0.5 ? Tema.Cian : Tema.Amarillo;
                    using var ventana = new SolidBrush(Color.FromArgb(150, luz));
                    g.FillRectangle(ventana, wx, wy, 2.5f, 3.5f);
                }
            }
            x += bw + 1.5f;
        }
    }

    private static void DibujarSuelo(Graphics g, float w, float h, float horizonte)
    {
        var rect = new RectangleF(0, horizonte, w, h - horizonte + 1);
        using (var suelo = new LinearGradientBrush(rect, Color.FromArgb(46, 12, 86), Tema.FondoProfundo, LinearGradientMode.Vertical))
            g.FillRectangle(suelo, rect);

        // Rejilla en perspectiva: las líneas horizontales se separan al acercarse, las verticales salen del horizonte.
        using (var lapiz = new Pen(Color.FromArgb(120, 255, 46, 147), 1.2f))
        {
            for (int i = 1; i <= 14; i++)
            {
                float t = i / 14f;
                float y = horizonte + (h - horizonte) * t * t;
                g.DrawLine(lapiz, 0, y, w, y);
            }
            for (int k = -16; k <= 16; k++)
                g.DrawLine(lapiz, w / 2f + k * w * 0.010f, horizonte, w / 2f + k * w * 0.15f, h);
        }

        // Brillo en la línea del horizonte
        var franja = new RectangleF(0, horizonte - 1.5f, w, 3f);
        using var brillo = new LinearGradientBrush(franja, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal);
        brillo.InterpolationColors = new ColorBlend
        {
            Positions = new[] { 0f, 0.5f, 1f },
            Colors = new[] { Color.FromArgb(0, 255, 214, 64), Color.FromArgb(230, 255, 214, 64), Color.FromArgb(0, 255, 214, 64) },
        };
        g.FillRectangle(brillo, franja);
    }

    private static void DibujarPalmera(Graphics g, float xBase, float yBase, float alto, float inclinacion, bool espejo)
    {
        float dir = espejo ? -1f : 1f;
        var corona = new PointF(xBase + dir * inclinacion, yBase - alto);
        using var silueta = new SolidBrush(Color.FromArgb(10, 4, 26));

        // Tronco: dos curvas que se estrechan hacia la corona.
        using (var tronco = new GraphicsPath())
        {
            tronco.AddBezier(
                new PointF(xBase - 7f, yBase),
                new PointF(xBase - 5f + dir * inclinacion * 0.2f, yBase - alto * 0.5f),
                new PointF(corona.X - 3f - dir * inclinacion * 0.3f, yBase - alto * 0.8f),
                new PointF(corona.X - 2f, corona.Y));
            tronco.AddBezier(
                new PointF(corona.X + 2f, corona.Y),
                new PointF(corona.X + 3f - dir * inclinacion * 0.3f, yBase - alto * 0.8f),
                new PointF(xBase + 5f + dir * inclinacion * 0.2f, yBase - alto * 0.5f),
                new PointF(xBase + 7f, yBase));
            tronco.CloseFigure();
            g.FillPath(silueta, tronco);
        }

        // Hojas: ocho «lanzas» curvadas que caen por su propio peso.
        float[] angulos = { -176f, -150f, -124f, -98f, -72f, -46f, -22f, -2f };
        for (int i = 0; i < angulos.Length; i++)
        {
            double a = angulos[i] * Math.PI / 180.0;
            float largo = alto * (0.26f + 0.04f * (i % 3));
            var punta = new PointF(
                corona.X + (float)Math.Cos(a) * largo,
                corona.Y + (float)Math.Sin(a) * largo + largo * 0.38f);
            var control = new PointF(
                corona.X + (float)Math.Cos(a) * largo * 0.5f,
                corona.Y + (float)Math.Sin(a) * largo * 0.5f - largo * 0.28f);
            var controlBajo = new PointF(control.X, control.Y + largo * 0.20f);

            using var hoja = new GraphicsPath();
            hoja.AddBezier(corona, control, control, punta);
            hoja.AddBezier(punta, controlBajo, controlBajo, corona);
            hoja.CloseFigure();
            g.FillPath(silueta, hoja);
        }
    }

    private static void DibujarTitulo(Graphics g, float w, float h)
    {
        using (var fuente = Tema.Crear(Tema.FamiliaTexto, 15f, FontStyle.Bold))
        using (var cian = new SolidBrush(Tema.Cian))
        using (var formato = new StringFormat { Alignment = StringAlignment.Center })
        {
            g.DrawString("PROYECTO 1  ·  ESTRUCTURAS DE DATOS III", fuente, cian, new RectangleF(0, h * 0.055f, w, 30f), formato);
        }

        const string titulo = "CIBERINTELIGENCIA";
        float tam = 100f;
        SizeF medida = Pintura.Medir(g, titulo, Tema.FamiliaTitulo, tam);
        tam = Math.Min(130f, tam * (w * 0.80f) / Math.Max(1f, medida.Width));
        medida = Pintura.Medir(g, titulo, Tema.FamiliaTitulo, tam);
        var origen = new PointF((w - medida.Width) / 2f, h * 0.105f);

        using (var sombra = new SolidBrush(Color.FromArgb(170, Tema.Cian)))
            Pintura.TextoContorno(g, titulo, Tema.FamiliaTitulo, tam,
                new PointF(origen.X + tam * 0.04f, origen.Y + tam * 0.04f), sombra, Color.Transparent, 0f, true);
        using (var relleno = new LinearGradientBrush(new RectangleF(origen, medida), Tema.Amarillo, Tema.Rosa, LinearGradientMode.Vertical))
            Pintura.TextoContorno(g, titulo, Tema.FamiliaTitulo, tam, origen, relleno, Tema.FondoProfundo, tam * 0.07f, true);

        // «2026» con dos barras laterales
        const string anio = "2026";
        float tamAnio = tam * 0.80f;
        SizeF medidaAnio = Pintura.Medir(g, anio, Tema.FamiliaTitulo, tamAnio);
        var origenAnio = new PointF((w - medidaAnio.Width) / 2f, origen.Y + medida.Height * 0.88f);
        using (var relleno = new LinearGradientBrush(new RectangleF(origenAnio, medidaAnio), Tema.Cian, Tema.Morado, LinearGradientMode.Vertical))
            Pintura.TextoContorno(g, anio, Tema.FamiliaTitulo, tamAnio, origenAnio, relleno, Tema.FondoProfundo, tamAnio * 0.07f, true);

        float yBarra = origenAnio.Y + medidaAnio.Height * 0.52f;
        float largoBarra = w * 0.14f;
        using (var izquierda = new LinearGradientBrush(new RectangleF(origenAnio.X - largoBarra - 24f, yBarra, largoBarra, 4f), Color.FromArgb(0, Tema.Rosa), Tema.Rosa, LinearGradientMode.Horizontal))
            g.FillRectangle(izquierda, origenAnio.X - largoBarra - 24f, yBarra, largoBarra, 4f);
        using (var derecha = new LinearGradientBrush(new RectangleF(origenAnio.X + medidaAnio.Width + 24f, yBarra, largoBarra, 4f), Tema.Rosa, Color.FromArgb(0, Tema.Rosa), LinearGradientMode.Horizontal))
            g.FillRectangle(derecha, origenAnio.X + medidaAnio.Width + 24f, yBarra, largoBarra, 4f);
    }
}
