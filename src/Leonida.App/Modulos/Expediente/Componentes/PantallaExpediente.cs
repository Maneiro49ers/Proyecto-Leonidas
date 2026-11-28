using System;
using System.Drawing;
using System.Windows.Forms;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Compartido.UI;
using Leonida.App.Compartido.Utils;
using Leonida.App.Modulos.Expediente.Modelos;
using Leonida.App.Modulos.Expediente.Servicios;

namespace Leonida.App.Modulos.Expediente.Componentes;

/// <summary>Pantalla 3 (spec §5): Fase 5 (ensamblado) y Fase 6 (carrusel circular + audio en bucle).</summary>
internal sealed class PantallaExpediente : UserControl
{
    /// <summary>Se dispara cuando el expediente queda ensamblado (el shell marca la fase como completa).</summary>
    public event Action? ExpedienteEnsamblado;

    private const string SinDespacho = "Primero ejecuta el despacho Round-Robin en la pestaña «Fases 3–4».";

    private readonly BotonNeon botonEnsamblar = Controles.Boton("Ensamblar Expediente Confidencial", principal: true);
    private readonly Label etiquetaResumen = Controles.Etiqueta(SinDespacho, suave: true);

    private readonly PictureBox imagen = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = Tema.FondoProfundo,
    };
    private readonly Label etiquetaPagina = new()
    {
        AutoSize = true,
        Font = Tema.FuenteTitulo,
        ForeColor = Tema.Rosa,
        Margin = new Padding(2, 6, 0, 2),
    };
    private readonly TextBox textoPagina = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        TabStop = false,
        ScrollBars = ScrollBars.Vertical,
        BorderStyle = BorderStyle.None,
        BackColor = Tema.Superficie,
        ForeColor = Tema.Texto,
        Font = Tema.FuenteLectura,
    };

    private readonly BotonNeon botonAnterior = Controles.Boton("<< Anterior");
    private readonly BotonNeon botonSiguiente = Controles.Boton("Siguiente >>");
    private readonly BotonNeon botonMusica = Controles.Boton("Pausar música");
    private readonly Label etiquetaAudio = Controles.Etiqueta("", suave: true);

    private readonly ReproductorAudio reproductor = new();
    private ColaConBicola<Registro>? colaGuardado;
    private Carrusel? carrusel;
    private Bicola<Pagina>? bicolaPaginas;
    private string audioActual = "";

    public PantallaExpediente()
    {
        BackColor = Tema.Fondo;
        Padding = new Padding(14, 10, 14, 10);
        botonEnsamblar.Enabled = false;
        botonMusica.Enabled = false;
        HabilitarNavegacion(false);

        var barraEnsamblar = Controles.Barra();
        barraEnsamblar.Controls.Add(botonEnsamblar);
        barraEnsamblar.Controls.Add(etiquetaResumen);

        var barraNavegacion = Controles.Barra();
        barraNavegacion.Controls.Add(botonAnterior);
        barraNavegacion.Controls.Add(botonSiguiente);
        barraNavegacion.Controls.Add(botonMusica);
        barraNavegacion.Controls.Add(Controles.Etiqueta("(o flechas ← →)", suave: true));
        barraNavegacion.Controls.Add(etiquetaAudio);

        var tarjetaImagen = new TarjetaHud { Dock = DockStyle.Fill, Acento = Tema.Rosa };
        tarjetaImagen.Controls.Add(imagen);

        var tarjetaTexto = new TarjetaHud { Dock = DockStyle.Fill, Acento = Tema.Cian };
        textoPagina.HandleCreated += (_, _) => TemaOscuro.Aplicar(textoPagina);
        tarjetaTexto.Controls.Add(textoPagina);

        var disposicion = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 68f));
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 32f));
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.Controls.Add(barraEnsamblar, 0, 0);
        disposicion.Controls.Add(tarjetaImagen, 0, 1);
        disposicion.Controls.Add(etiquetaPagina, 0, 2);
        disposicion.Controls.Add(tarjetaTexto, 0, 3);
        disposicion.Controls.Add(barraNavegacion, 0, 4);
        Controls.Add(disposicion);

        botonEnsamblar.Click += (_, _) => Ensamblar();
        botonAnterior.Click += (_, _) => Renderizar(carrusel?.Anterior());
        botonSiguiente.Click += (_, _) => Renderizar(carrusel?.Siguiente());
        botonMusica.Click += (_, _) => AlternarMusica();
    }

    /// <summary>El shell entrega colaGuardado de la Fase 3. Borra cualquier expediente anterior.</summary>
    public void RecibirGuardado(ColaConBicola<Registro> guardado)
    {
        Reiniciar();
        colaGuardado = guardado;
        botonEnsamblar.Enabled = true;
        etiquetaResumen.Text = $"colaGuardado lista: {guardado.Cantidad} registros.";
    }

    /// <summary>Ya no hay despacho válido: detiene el audio y limpia el carrusel.</summary>
    public void Reiniciar()
    {
        DetenerAudio();
        LiberarImagenes();
        colaGuardado = null;
        carrusel = null;
        audioActual = "";
        botonEnsamblar.Enabled = false;
        etiquetaResumen.Text = SinDespacho;
        Renderizar(null);
        HabilitarNavegacion(false);
    }

    /// <summary>Lo llama el shell en FormClosing: el bucle de audio debe detenerse y liberarse.</summary>
    public void DetenerAudio()
    {
        reproductor.Detener();
        botonMusica.Enabled = false;
        botonMusica.Text = "Pausar música";
        etiquetaAudio.Text = "";
    }

    /// <summary>
    /// Libera con <c>Dispose</c> los Bitmaps de las páginas (guía oficial de imágenes). Lo llama el shell en
    /// FormClosing y la propia pantalla antes de armar otro expediente.
    /// </summary>
    public void LiberarImagenes()
    {
        imagen.Image = null; // el PictureBox no debe quedar pintando un Bitmap liberado
        if (bicolaPaginas == null) return;
        Pagina[] paginas = bicolaPaginas.Recorrer();
        for (int i = 0; i < paginas.Length; i++)
            paginas[i].Imagen?.Dispose(); // varias páginas pueden compartir imagen: liberar dos veces no falla
        bicolaPaginas = null;
    }

    /// <summary>Se volvió a las fases: si ya hay un expediente ensamblado, su audio suena de nuevo.</summary>
    public void ReanudarAudio()
    {
        if (carrusel == null) return;
        if (reproductor.Pausado) return;
        if (!reproductor.Reproduciendo) IniciarAudio(audioActual);
    }

    /// <summary>Flechas ← → del teclado (las reenvía el formulario). Devuelve <c>true</c> si la usó.</summary>
    public bool Navegar(Keys tecla)
    {
        if (carrusel == null || carrusel.Total == 0) return false;
        if (tecla == Keys.Right) { Renderizar(carrusel.Siguiente()); return true; }
        if (tecla == Keys.Left) { Renderizar(carrusel.Anterior()); return true; }
        return false;
    }

    // ── Fase 5 ───────────────────────────────────────────────

    /// <summary>Fase 5 — StoryBuilder sobre colaGuardado; su resultado pasa a la Fase 6 (Carousel).</summary>
    internal void Ensamblar()
    {
        if (colaGuardado == null) return;

        ResultadoExpediente resultado = ConstructorHistorias.StoryBuilder(colaGuardado);
        botonEnsamblar.Enabled = false; // colaGuardado quedó vacía

        Carousel(resultado.Paginas, resultado.AudioBase64);
        ExpedienteEnsamblado?.Invoke();

        if (!resultado.Advertencias.EstaVacia())
            MessageBox.Show(this, string.Join("\n", resultado.Advertencias.Recorrer()),
                "Advertencias del expediente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // ── Fase 6 ───────────────────────────────────────────────

    /// <summary>
    /// Fase 6 — Carousel(bicolaPaginas, audioBase64): recibe únicamente la bicola de páginas y el audio.
    /// Muestra siempre <c>VerFrente()</c>, rota la bicola con los botones o las flechas y reproduce el audio en bucle.
    /// </summary>
    internal void Carousel(Bicola<Pagina> bicolaPaginas, string audioBase64)
    {
        LiberarImagenes(); // las de un expediente anterior, si lo hubo
        this.bicolaPaginas = bicolaPaginas;
        carrusel = new Carrusel(bicolaPaginas);
        etiquetaResumen.Text = carrusel.Total == 0
            ? "El expediente no tiene páginas: no llegó ningún registro TEXTO."
            : $"Expediente ensamblado: {carrusel.Total} páginas.";
        HabilitarNavegacion(carrusel.Total > 1);
        Renderizar(carrusel.Actual);

        audioActual = audioBase64;
        IniciarAudio(audioActual);
    }

    private void Renderizar(Pagina? pagina)
    {
        if (pagina == null)
        {
            imagen.Image = null;
            etiquetaPagina.Text = "";
            textoPagina.Text = "";
            return;
        }
        imagen.Image = pagina.Imagen; // null si aún no había llegado ninguna IMAGEN
        etiquetaPagina.Text = $"PÁGINA {pagina.Numero} DE {carrusel?.Total ?? 0}"
            + (pagina.Imagen == null ? "  ·  SIN IMAGEN" : "");
        textoPagina.Text = pagina.Descripcion;
    }

    private void IniciarAudio(string audioBase64)
    {
        if (audioBase64.Length == 0)
        {
            botonMusica.Enabled = false;
            botonMusica.Text = "Pausar música";
            etiquetaAudio.ForeColor = Tema.TextoSuave;
            etiquetaAudio.Text = "Sin audio en el expediente.";
            return;
        }
        if (OpcionesApp.SinAudio)
        {
            botonMusica.Enabled = false;
            botonMusica.Text = "Pausar música";
            etiquetaAudio.ForeColor = Tema.TextoSuave;
            etiquetaAudio.Text = "Audio desactivado (modo sin audio).";
            return;
        }
        try
        {
            reproductor.Iniciar(audioBase64);
            botonMusica.Enabled = true;
            botonMusica.Text = "Pausar música";
            etiquetaAudio.ForeColor = Tema.Exito;
            etiquetaAudio.Text = "♪ Reproduciendo audio de fondo en bucle...";
        }
        catch (FormatException e)
        {
            etiquetaAudio.ForeColor = Tema.Peligro;
            etiquetaAudio.Text = "Audio no reproducible: " + e.Message;
        }
    }

    private void AlternarMusica()
    {
        try
        {
            if (reproductor.Pausado)
            {
                reproductor.Reanudar();
                botonMusica.Text = "Pausar música";
                etiquetaAudio.ForeColor = Tema.Exito;
                etiquetaAudio.Text = "♪ Reproduciendo audio de fondo en bucle...";
            }
            else if (reproductor.Reproduciendo)
            {
                reproductor.Pausar();
                botonMusica.Text = "Reanudar música";
                etiquetaAudio.ForeColor = Tema.TextoSuave;
                etiquetaAudio.Text = "♪ Audio pausado.";
            }
        }
        catch (FormatException e)
        {
            etiquetaAudio.ForeColor = Tema.Peligro;
            etiquetaAudio.Text = "Audio no reproducible: " + e.Message;
        }
    }

    private void HabilitarNavegacion(bool habilitar)
    {
        botonAnterior.Enabled = habilitar;
        botonSiguiente.Enabled = habilitar;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            reproductor.Dispose();
            LiberarImagenes();
        }
        base.Dispose(disposing);
    }
}
