using System;
using System.Windows.Forms;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Compartido.UI;
using Leonida.App.Modulos.Despacho.Modelos;
using Leonida.App.Modulos.Despacho.Servicios;

namespace Leonida.App.Modulos.Despacho.Componentes;

/// <summary>Pantalla 2 (spec §5): Fase 3 (Round-Robin y jammer) y Fase 4 (destrucción confirmada).</summary>
internal sealed class PantallaDespacho : UserControl
{
    /// <summary>Se dispara al terminar el despacho con colaGuardado; el shell se la pasa a Expediente.</summary>
    public event Action<ColaConBicola<Registro>>? DespachoTerminado;

    private const string SinCanales = "Primero carga y clasifica el archivo en la pestaña «Fases 1–2».";

    private readonly BotonNeon botonDespachar = Controles.Boton("Ejecutar Despacho Round-Robin", principal: true);
    private readonly Label etiquetaDespacho = Controles.Etiqueta(SinCanales, suave: true);

    private readonly Label tituloGuardado = Controles.Etiqueta("colaGuardado");
    private readonly Label tituloEliminados = Controles.Etiqueta("colaEliminados");
    private readonly Label tituloBitacora = Controles.Etiqueta("Bitácora de turnos");
    private readonly ListaHud listaGuardado = Controles.Lista();
    private readonly ListaHud listaEliminados = Controles.Lista();
    private readonly ListaHud listaBitacora = Controles.Lista();

    private readonly BotonNeon botonDestruir = Controles.Boton("Confirmar Destrucción de Señuelos");
    private readonly Label etiquetaReporte = Controles.Etiqueta("", suave: true);

    private ColaConBicola<Registro>? canal1, canal2, canal3;
    private ColaConBicola<Registro>? eliminados;

    public PantallaDespacho()
    {
        BackColor = Tema.Fondo;
        Padding = new Padding(14, 10, 14, 10);
        botonDespachar.Enabled = false;
        botonDestruir.Estilo = EstiloBoton.Peligro;
        botonDestruir.Enabled = false;

        var barraDespacho = Controles.Barra();
        barraDespacho.Controls.Add(botonDespachar);
        barraDespacho.Controls.Add(etiquetaDespacho);

        var columnas = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        columnas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        columnas.Controls.Add(Controles.ListaConTitulo(tituloGuardado, listaGuardado, Tema.Cian), 0, 0);
        columnas.Controls.Add(Controles.ListaConTitulo(tituloEliminados, listaEliminados, Tema.Peligro), 1, 0);
        columnas.Controls.Add(Controles.ListaConTitulo(tituloBitacora, listaBitacora, Tema.Morado), 2, 0);

        var barraDestruccion = Controles.Barra();
        barraDestruccion.Controls.Add(botonDestruir);
        barraDestruccion.Controls.Add(etiquetaReporte);

        var disposicion = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.Controls.Add(barraDespacho, 0, 0);
        disposicion.Controls.Add(columnas, 0, 1);
        disposicion.Controls.Add(barraDestruccion, 0, 2);
        Controls.Add(disposicion);

        botonDespachar.Click += (_, _) => Despachar();
        botonDestruir.Click += (_, _) => ConfirmarDestruccion();
    }

    /// <summary>El shell entrega las 3 colas de canal de la Fase 2. Borra cualquier despacho anterior.</summary>
    public void RecibirCanales(ColaConBicola<Registro> c1, ColaConBicola<Registro> c2, ColaConBicola<Registro> c3)
    {
        canal1 = c1;
        canal2 = c2;
        canal3 = c3;
        Limpiar();
        etiquetaDespacho.Text = $"Canales listos: {c1.Cantidad} · {c2.Cantidad} · {c3.Cantidad} registros.";
        botonDespachar.Enabled = true;
    }

    /// <summary>Se cargó otro archivo: no hay canales que despachar.</summary>
    public void Reiniciar()
    {
        canal1 = canal2 = canal3 = null;
        Limpiar();
        etiquetaDespacho.Text = SinCanales;
        botonDespachar.Enabled = false;
    }

    // ── Fase 3 ───────────────────────────────────────────────

    /// <summary>Fase 3: reparte los canales en Round-Robin y muestra colaGuardado, colaEliminados y la bitácora.</summary>
    internal void Despachar()
    {
        if (canal1 == null || canal2 == null || canal3 == null) return;

        ResultadoDespacho resultado = DespachadorRoundRobin.RoundRobinSimulator(canal1, canal2, canal3);
        eliminados = resultado.Eliminados;

        Mostrar(listaGuardado, resultado.Guardado.Recorrer());
        Mostrar(listaEliminados, resultado.Eliminados.Recorrer());
        Mostrar(listaBitacora, resultado.Bitacora.Recorrer());
        tituloGuardado.Text = $"colaGuardado · {resultado.Guardado.Cantidad}";
        tituloEliminados.Text = $"colaEliminados · {resultado.Eliminados.Cantidad}";
        tituloBitacora.Text = $"Bitácora · {resultado.Vueltas} vueltas";

        // Los canales quedaron vacíos: para repetir hay que volver a clasificar.
        botonDespachar.Enabled = false;
        etiquetaDespacho.Text = $"Despacho terminado · {resultado.Inversiones} jammer(s) INVERTIR aplicados. "
            + "Para repetirlo, vuelve a clasificar en «Fases 1–2».";
        botonDestruir.Enabled = !resultado.Eliminados.EstaVacia();
        etiquetaReporte.Text = resultado.Eliminados.EstaVacia() ? "No hay paquetes señuelo." : "";

        DespachoTerminado?.Invoke(resultado.Guardado);
    }

    // ── Fase 4 ───────────────────────────────────────────────

    private void ConfirmarDestruccion()
    {
        if (eliminados == null || eliminados.EstaVacia()) return;

        DialogResult respuesta = MessageBox.Show(this,
            $"Se destruirán definitivamente {eliminados.Cantidad} paquetes señuelo de colaEliminados.\n¿Confirmas la destrucción?",
            "Confirmar destrucción", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (respuesta != DialogResult.Yes) return;

        string reporte = DestruirConfirmado();
        MessageBox.Show(this, reporte, "Reporte de destrucción", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Fase 4 ya confirmada por el usuario: llama a <c>Destroyer</c>, que vacía colaEliminados, y muestra el
    /// reporte en pantalla. Devuelve el reporte. Solo se llama tras el «Sí» (o desde las capturas automáticas).
    /// </summary>
    internal string DestruirConfirmado()
    {
        if (eliminados == null) return "";

        string reporte = Destructor.Destroyer(eliminados);
        string[] lineas = reporte.Split('\n');

        // colaEliminados quedó vacía: su lista pasa a mostrar el reporte en pantalla.
        listaEliminados.Rellenar(lineas);
        tituloEliminados.Text = "Reporte de destrucción";
        botonDestruir.Enabled = false;
        etiquetaReporte.Text = lineas[0];
        return reporte;
    }

    private static void Mostrar<T>(ListaHud lista, T[] elementos)
    {
        var lineas = new string[elementos.Length];
        for (int i = 0; i < elementos.Length; i++) lineas[i] = elementos[i]!.ToString()!;
        lista.Rellenar(lineas);
    }

    private void Limpiar()
    {
        eliminados = null;
        listaGuardado.Vaciar();
        listaEliminados.Vaciar();
        listaBitacora.Vaciar();
        tituloGuardado.Text = "colaGuardado";
        tituloEliminados.Text = "colaEliminados";
        tituloBitacora.Text = "Bitácora de turnos";
        botonDestruir.Enabled = false;
        etiquetaReporte.Text = "";
    }
}
