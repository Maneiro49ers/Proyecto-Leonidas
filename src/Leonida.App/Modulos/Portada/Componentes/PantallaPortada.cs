using System;
using System.Drawing;
using System.Windows.Forms;
using Leonida.App.Compartido.UI;
using Leonida.App.Modulos.Portada.Modelos;
using Leonida.App.Modulos.Portada.Servicios;

namespace Leonida.App.Modulos.Portada.Componentes;

/// <summary>
/// Pantalla 0 (obligatoria): identifica al equipo antes de dar acceso a las fases.
/// Lleva una ilustración de atardecer neón y una música original en bucle que se puede silenciar.
/// </summary>
internal sealed class PantallaPortada : UserControl
{
    /// <summary>Se dispara al pulsar «Iniciar Sistema de Ciberinteligencia».</summary>
    public event EventHandler? IniciarSolicitado;

    private readonly MusicaPortada musica = new();
    private readonly BotonNeon botonMusica = Controles.Boton("♪ Música: sí");
    private bool musicaDeseada = true;

    public PantallaPortada()
    {
        BackColor = Tema.FondoProfundo;
        var escena = new EscenaPortada { Dock = DockStyle.Fill };

        // Tarjeta del equipo
        var integrantes = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = Tema.Superficie,
        };
        integrantes.Controls.Add(new Label
        {
            Text = "EQUIPO  ·  SECCIÓN " + DatosEquipo.Seccion,
            AutoSize = true,
            Font = Tema.FuenteSeccion,
            ForeColor = Tema.Rosa,
            Margin = new Padding(0, 2, 0, 8),
        });
        for (int i = 0; i < DatosEquipo.Integrantes.Length; i++)
        {
            Integrante integrante = DatosEquipo.Integrantes[i];
            integrantes.Controls.Add(new Label
            {
                Text = $"{integrante.Nombre} {integrante.Apellido}   ·   C.I. {integrante.Cedula}",
                AutoSize = true,
                Font = Tema.FuenteLectura,
                ForeColor = Tema.Texto,
                Margin = new Padding(0, 0, 0, 4),
            });
        }
        var tarjeta = new TarjetaHud
        {
            Acento = Tema.Rosa,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(540, 0),
            Padding = new Padding(22, 16, 22, 14),
        };
        tarjeta.Controls.Add(integrantes);

        // Botones
        var iniciar = Controles.Boton("Iniciar Sistema de Ciberinteligencia", principal: true);
        iniciar.Click += (_, _) => IniciarSolicitado?.Invoke(this, EventArgs.Empty);
        botonMusica.Click += (_, _) => AlternarMusica();
        botonMusica.Margin = new Padding(0);
        iniciar.Margin = new Padding(0, 0, 14, 0);
        var botones = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
        };
        botones.Controls.Add(iniciar);
        botones.Controls.Add(botonMusica);

        escena.Controls.Add(tarjeta);
        escena.Controls.Add(botones);
        Controls.Add(escena);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!musica.Iniciar()) botonMusica.Text = "♪ Música: no";
    }

    private void AlternarMusica()
    {
        if (musica.Sonando)
        {
            musicaDeseada = false;
            musica.Detener();
            botonMusica.Text = "♪ Música: no";
        }
        else
        {
            musicaDeseada = true;
            if (musica.Iniciar()) botonMusica.Text = "♪ Música: sí";
        }
    }

    /// <summary>Se volvió a la portada: la música suena de nuevo, salvo que el usuario la haya silenciado.</summary>
    public void ReanudarMusica()
    {
        if (!musicaDeseada || musica.Sonando) return;
        botonMusica.Text = musica.Iniciar() ? "♪ Música: sí" : "♪ Música: no";
    }

    /// <summary>La portada ya no se muestra (o se cierra la ventana): detiene y libera la música.</summary>
    public void DetenerMusica()
    {
        musica.Detener();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) musica.Dispose();
        base.Dispose(disposing);
    }
}
