using System;
using System.Drawing;
using System.Windows.Forms;

namespace Leonida.App.Compartido.UI;

/// <summary>
/// Barra de pestañas hecha con <see cref="BotonNeon"/>: la activa va en degradado rosa → naranja y las
/// fases terminadas llevan una marca ✓. Son botones reales, así que se pueden usar con Tab y Espacio.
/// </summary>
internal sealed class BarraPestanas : FlowLayoutPanel
{
    private BotonNeon[] botones = new BotonNeon[0];

    /// <summary>Se dispara al elegir una pestaña, con su índice.</summary>
    public event Action<int>? SeleccionCambiada;

    public int Seleccionada { get; private set; } = -1;

    public BarraPestanas()
    {
        Dock = DockStyle.Top;
        Height = 60;
        BackColor = Tema.FondoProfundo;
        Padding = new Padding(16, 9, 16, 6);
        WrapContents = false;
    }

    /// <summary>Agrega una pestaña al final y devuelve su índice.</summary>
    public int Agregar(string titulo)
    {
        int indice = botones.Length;
        var boton = new BotonNeon
        {
            Text = titulo,
            ReservarMarca = true,
            Margin = new Padding(0, 0, 14, 0),
        };
        boton.Click += (_, _) => Seleccionar(indice);

        var nuevos = new BotonNeon[indice + 1];
        Array.Copy(botones, nuevos, indice);
        nuevos[indice] = boton;
        botones = nuevos;

        Controls.Add(boton);
        return indice;
    }

    public void Seleccionar(int indice)
    {
        if (indice < 0 || indice >= botones.Length) return;
        Seleccionada = indice;
        for (int i = 0; i < botones.Length; i++)
            botones[i].Estilo = i == indice ? EstiloBoton.Principal : EstiloBoton.Normal;
        SeleccionCambiada?.Invoke(indice);
    }

    /// <summary>Pone o quita la marca ✓ de una pestaña (fase completada).</summary>
    public void Marcar(int indice, bool completada)
    {
        if (indice >= 0 && indice < botones.Length) botones[indice].Marca = completada;
    }
}
