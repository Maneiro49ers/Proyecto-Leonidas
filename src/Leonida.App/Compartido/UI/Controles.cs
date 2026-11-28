using System.Drawing;
using System.Windows.Forms;

namespace Leonida.App.Compartido.UI;

/// <summary>Fábrica de controles con el estilo del <see cref="Tema"/>, para que todas las pantallas se vean igual.</summary>
internal static class Controles
{
    public static BotonNeon Boton(string texto, bool principal = false)
    {
        return new BotonNeon
        {
            Text = texto,
            Estilo = principal ? EstiloBoton.Principal : EstiloBoton.Normal,
        };
    }

    public static ListaHud Lista()
    {
        return new ListaHud();
    }

    public static Label Etiqueta(string texto, bool suave = false)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Font = Tema.FuenteBase,
            ForeColor = suave ? Tema.TextoSuave : Tema.Texto,
            Margin = new Padding(0, 8, 10, 0),
        };
    }

    /// <summary>Barra horizontal de botones y etiquetas.</summary>
    public static FlowLayoutPanel Barra()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 6, 0, 6),
        };
    }

    /// <summary>Tarjeta HUD con un título (p. ej. «Canal 1 · 12 en cola») encima de una lista.</summary>
    public static TarjetaHud ListaConTitulo(Label titulo, ListaHud lista, Color acento)
    {
        titulo.Font = Tema.FuenteSeccion;
        titulo.ForeColor = acento;
        titulo.AutoSize = true;
        titulo.Margin = new Padding(0, 4, 0, 8);

        var disposicion = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Tema.Superficie,
        };
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        disposicion.Controls.Add(titulo, 0, 0);
        disposicion.Controls.Add(lista, 0, 1);

        var tarjeta = new TarjetaHud { Dock = DockStyle.Fill, Acento = acento };
        tarjeta.Controls.Add(disposicion);
        return tarjeta;
    }
}
