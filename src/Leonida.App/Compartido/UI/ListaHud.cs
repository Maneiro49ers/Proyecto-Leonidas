using System;
using System.Drawing;
using System.Windows.Forms;

namespace Leonida.App.Compartido.UI;

/// <summary>
/// Lista de texto con filas alternadas y una barra de color por operación (AUDIO, IMAGEN, DESTRUIR…).
/// Al ser de dibujo propio la barra horizontal no se calcula sola: usar <see cref="Rellenar"/>.
/// </summary>
internal sealed class ListaHud : ListBox
{
    private const int MargenIzquierdo = 12;

    public ListaHud()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        ItemHeight = 24;
        BorderStyle = BorderStyle.None;
        BackColor = Tema.Superficie;
        ForeColor = Tema.Texto;
        Font = Tema.FuenteMono;
        IntegralHeight = false;
        HorizontalScrollbar = true;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        TemaOscuro.Aplicar(this);
    }

    /// <summary>Reemplaza el contenido y ajusta la barra de desplazamiento horizontal al texto más largo.</summary>
    public void Rellenar(string[] lineas)
    {
        BeginUpdate();
        Items.Clear();
        int ancho = 0;
        for (int i = 0; i < lineas.Length; i++)
        {
            Items.Add(lineas[i]);
            int medido = TextRenderer.MeasureText(lineas[i], Font, new Size(int.MaxValue, ItemHeight),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
            if (medido > ancho) ancho = medido;
        }
        HorizontalExtent = ancho + MargenIzquierdo + 20;
        EndUpdate();
    }

    public void Vaciar()
    {
        Items.Clear();
        HorizontalExtent = 0;
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        Graphics g = e.Graphics;
        Rectangle fila = e.Bounds;
        bool seleccionada = (e.State & DrawItemState.Selected) != 0;
        string texto = GetItemText(Items[e.Index]) ?? "";

        Color fondo = seleccionada ? Tema.SuperficieAlta : (e.Index % 2 == 0 ? Tema.Superficie : Tema.SuperficieZebra);
        using (var pincel = new SolidBrush(fondo)) g.FillRectangle(pincel, fila);

        // La barra de color queda fija a la izquierda aunque se desplace el texto.
        Color acento = ColorOperacion.De(texto);
        if (acento.A != 0)
        {
            using var barra = new SolidBrush(acento);
            g.FillRectangle(barra, ClientRectangle.Left, fila.Top + 2, 4, fila.Height - 4);
        }

        TextRenderer.DrawText(g, texto, Font, new Rectangle(fila.Left + MargenIzquierdo, fila.Top, fila.Width, fila.Height),
            seleccionada ? Color.White : Tema.Texto,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
    }
}
