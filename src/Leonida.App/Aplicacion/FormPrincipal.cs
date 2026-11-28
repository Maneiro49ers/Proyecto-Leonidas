using System.Drawing;
using System.Windows.Forms;
using Leonida.App.Compartido.UI;
using Leonida.App.Modulos.Despacho.Componentes;
using Leonida.App.Modulos.Expediente.Componentes;
using Leonida.App.Modulos.Portada.Componentes;
using Leonida.App.Modulos.Recepcion.Componentes;

namespace Leonida.App.Aplicacion;

/// <summary>
/// Shell de la aplicación: muestra la Portada y, al pulsar «Iniciar», el panel de fases con su barra de pestañas.
/// Es la única pieza que conoce a todos los módulos; los módulos no se conocen entre sí:
/// cada pantalla avisa con un evento y el shell le pasa el resultado a la siguiente.
/// </summary>
internal sealed class FormPrincipal : Form
{
    private const int PestanaRecepcion = 0;
    private const int PestanaDespacho = 1;
    private const int PestanaExpediente = 2;

    private readonly Panel contenedor = new() { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
    private readonly PantallaPortada portada = new();
    private BarraPestanas? barra;
    private Control[] pantallas = new Control[0];
    private Panel? shell;          // panel de fases: se arma una vez y se conserva al volver a la portada
    private bool enFases;

    // Accesibles para las capturas automáticas de pantalla (pruebas/Leonida.Pruebas).
    internal PantallaRecepcion? Recepcion { get; private set; }
    internal PantallaDespacho? Despacho { get; private set; }
    internal PantallaExpediente? Expediente { get; private set; }

    public FormPrincipal()
    {
        Text = "Ciberinteligencia 2026 — Proyecto 1 · Estructuras de Datos III";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1024, 700);
        BackColor = Tema.Fondo;
        Font = Tema.FuenteBase;

        // Fase 6: el formulario recibe las teclas antes que sus controles y navega el carrusel en KeyDown.
        KeyPreview = true;
        KeyDown += AlPresionarTecla;

        Controls.Add(contenedor);

        portada.IniciarSolicitado += (_, _) => IrAFases();
        Mostrar(portada);
    }

    /// <summary>
    /// Quita la portada (y su música) y muestra el panel de fases. La primera vez lo arma; las siguientes
    /// vuelve a mostrar el mismo, con lo que ya se había procesado.
    /// </summary>
    internal void IrAFases()
    {
        portada.DetenerMusica();
        if (shell == null) ArmarFases();
        Mostrar(shell!);
        enFases = true;
        Expediente?.ReanudarAudio();
    }

    /// <summary>Vuelve a la portada: detiene el audio del carrusel y reanuda la música. Lo procesado se conserva.</summary>
    internal void IrAPortada()
    {
        Expediente?.DetenerAudio();
        enFases = false;
        Mostrar(portada);
        portada.ReanudarMusica();
    }

    private void ArmarFases()
    {
        var recepcion = new PantallaRecepcion();
        var despacho = new PantallaDespacho();
        var expediente = new PantallaExpediente();
        Recepcion = recepcion;
        Despacho = despacho;
        Expediente = expediente;
        pantallas = new Control[] { recepcion, despacho, expediente };

        var pestanas = new BarraPestanas();
        pestanas.Agregar("Fases 1–2 · Carga y clasificación");
        pestanas.Agregar("Fases 3–4 · Round-Robin y limpieza");
        pestanas.Agregar("Fases 5–6 · Expediente y carrusel");
        pestanas.SeleccionCambiada += MostrarPantalla;
        barra = pestanas;

        // Fase 2 → Fase 3: las 3 colas de canal. Un despacho o expediente anterior deja de valer.
        recepcion.ClasificacionTerminada += resultado =>
        {
            expediente.Reiniciar();
            despacho.RecibirCanales(resultado.Canal1, resultado.Canal2, resultado.Canal3);
            pestanas.Marcar(PestanaRecepcion, true);
            pestanas.Marcar(PestanaDespacho, false);
            pestanas.Marcar(PestanaExpediente, false);
        };
        recepcion.ClasificacionInvalidada += () =>
        {
            expediente.Reiniciar();
            despacho.Reiniciar();
            pestanas.Marcar(PestanaRecepcion, false);
            pestanas.Marcar(PestanaDespacho, false);
            pestanas.Marcar(PestanaExpediente, false);
        };

        // Fase 3 → Fase 5: colaGuardado.
        despacho.DespachoTerminado += guardado =>
        {
            expediente.RecibirGuardado(guardado);
            pestanas.Marcar(PestanaDespacho, true);
            pestanas.Marcar(PestanaExpediente, false);
        };
        expediente.ExpedienteEnsamblado += () => pestanas.Marcar(PestanaExpediente, true);

        var contenido = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        for (int i = 0; i < pantallas.Length; i++)
        {
            pantallas[i].Dock = DockStyle.Fill;
            pantallas[i].Visible = false;
            contenido.Controls.Add(pantallas[i]);
        }

        var encabezado = new EncabezadoApp();
        encabezado.VolverSolicitado += IrAPortada;

        // Orden de acople: lo último que se agrega se acopla primero (queda más arriba).
        shell = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Fondo };
        shell.Controls.Add(contenido);
        shell.Controls.Add(pestanas);
        shell.Controls.Add(encabezado);

        pestanas.Seleccionar(PestanaRecepcion);
    }

    /// <summary>Elige la pestaña activa por índice (0 = Fases 1–2, 1 = Fases 3–4, 2 = Fases 5–6).</summary>
    internal void SeleccionarPestana(int indice)
    {
        barra?.Seleccionar(indice);
    }

    private void MostrarPantalla(int indice)
    {
        for (int i = 0; i < pantallas.Length; i++) pantallas[i].Visible = i == indice;
    }

    // ── Teclado del carrusel (Fase 6) ────────────────────────

    private bool CarruselVisible => enFases && barra != null && barra.Seleccionada == PestanaExpediente;

    private void AlPresionarTecla(object? sender, KeyEventArgs e)
    {
        if ((e.KeyCode == Keys.Left || e.KeyCode == Keys.Right) && CarruselVisible && Expediente!.Navegar(e.KeyCode))
            e.Handled = true;
    }

    /// <summary>
    /// Las flechas son «teclas de diálogo»: si el foco está en un botón, Windows Forms las usa para
    /// mover el foco y nunca llegan a KeyDown, aunque KeyPreview esté activo. Por eso, con el carrusel
    /// visible, se reenvían aquí al mismo manejador de KeyDown.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if ((keyData == Keys.Left || keyData == Keys.Right) && CarruselVisible)
        {
            var evento = new KeyEventArgs(keyData);
            OnKeyDown(evento);
            if (evento.Handled) return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ── Composición ──────────────────────────────────────────

    private void Mostrar(Control pantalla)
    {
        contenedor.Controls.Clear();
        pantalla.Dock = DockStyle.Fill;
        contenedor.Controls.Add(pantalla);
    }

    /// <summary>Detiene la música de la portada y el audio del carrusel, y libera las imágenes del expediente.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        portada.DetenerMusica();
        Expediente?.DetenerAudio();
        Expediente?.LiberarImagenes();
        base.OnFormClosing(e);
    }
}
