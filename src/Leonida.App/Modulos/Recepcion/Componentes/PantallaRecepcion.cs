using System;
using System.IO;
using System.Windows.Forms;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Compartido.UI;
using Leonida.App.Compartido.Utils;
using Leonida.App.Modulos.Recepcion.Modelos;
using Leonida.App.Modulos.Recepcion.Servicios;

namespace Leonida.App.Modulos.Recepcion.Componentes;

/// <summary>Pantalla 1 (spec §5): Fase 1 (carga con vista previa) y Fase 2 (clasificación por canales).</summary>
internal sealed class PantallaRecepcion : UserControl
{
    /// <summary>Se dispara cada vez que se clasifican los canales; el shell se lo pasa a Despacho.</summary>
    public event Action<ResultadoClasificacion>? ClasificacionTerminada;

    /// <summary>Se dispara al cargar otro archivo: la clasificación anterior deja de valer.</summary>
    public event Action? ClasificacionInvalidada;

    private readonly BotonNeon botonCargar = Controles.Boton("Cargar transmisiones.txt", principal: true);
    private readonly Label etiquetaArchivo = Controles.Etiqueta("Ningún archivo cargado.", suave: true);
    private readonly Label tituloVistaPrevia = Controles.Etiqueta("Vista previa del archivo");
    private readonly ListaHud listaVistaPrevia = Controles.Lista();

    private readonly BotonNeon botonProcesar = Controles.Boton("Procesar y Clasificar Canales", principal: true);
    private readonly Label etiquetaResumen = Controles.Etiqueta("", suave: true);

    private readonly Label tituloCanal1 = Controles.Etiqueta("Canal 1");
    private readonly Label tituloCanal2 = Controles.Etiqueta("Canal 2");
    private readonly Label tituloCanal3 = Controles.Etiqueta("Canal 3");
    private readonly ListaHud listaCanal1 = Controles.Lista();
    private readonly ListaHud listaCanal2 = Controles.Lista();
    private readonly ListaHud listaCanal3 = Controles.Lista();

    private string? contenido;             // salida de FileReader (Fase 1), entrada de ChannelEnqueuer (Fase 2)
    private ColaConBicola<string>? lineas; // solo para la vista previa

    public PantallaRecepcion()
    {
        BackColor = Tema.Fondo;
        Padding = new Padding(14, 10, 14, 10);
        botonProcesar.Enabled = false;

        var barraCarga = Controles.Barra();
        barraCarga.Controls.Add(botonCargar);
        barraCarga.Controls.Add(etiquetaArchivo);

        var barraProceso = Controles.Barra();
        barraProceso.Controls.Add(botonProcesar);
        barraProceso.Controls.Add(etiquetaResumen);

        var canales = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        for (int i = 0; i < 3; i++) canales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        canales.Controls.Add(Controles.ListaConTitulo(tituloCanal1, listaCanal1, Tema.Rosa), 0, 0);
        canales.Controls.Add(Controles.ListaConTitulo(tituloCanal2, listaCanal2, Tema.Cian), 1, 0);
        canales.Controls.Add(Controles.ListaConTitulo(tituloCanal3, listaCanal3, Tema.Amarillo), 2, 0);

        var disposicion = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 40f));
        disposicion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        disposicion.RowStyles.Add(new RowStyle(SizeType.Percent, 60f));
        disposicion.Controls.Add(barraCarga, 0, 0);
        disposicion.Controls.Add(Controles.ListaConTitulo(tituloVistaPrevia, listaVistaPrevia, Tema.Morado), 0, 1);
        disposicion.Controls.Add(barraProceso, 0, 2);
        disposicion.Controls.Add(canales, 0, 3);
        Controls.Add(disposicion);

        botonCargar.Click += (_, _) => ElegirArchivo();
        botonProcesar.Click += (_, _) => Clasificar();
    }

    // ── Fase 1 ───────────────────────────────────────────────

    private void ElegirArchivo()
    {
        using var dialogo = new OpenFileDialog
        {
            Title = "Seleccionar el expediente interceptado",
            Filter = "Transmisiones (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
            FileName = LectorArchivo.NombreArchivo,
            InitialDirectory = LectorArchivo.CarpetaDatos() ?? "",
        };
        if (dialogo.ShowDialog(this) == DialogResult.OK) CargarDesdeRuta(dialogo.FileName);
    }

    /// <summary>Fase 1: lee el archivo y muestra su vista previa truncada.</summary>
    internal void CargarDesdeRuta(string ruta)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            contenido = LectorArchivo.FileReader(ruta);
            lineas = LectorArchivo.Lineas(contenido);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"No se pudo leer el archivo:\n{e.Message}", "Error de lectura",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        // Vista previa truncada: nunca se vuelca el Base64 completo a un control.
        string[] todas = lineas.Recorrer();
        var vista = new string[todas.Length];
        for (int i = 0; i < todas.Length; i++)
            vista[i] = $"{i + 1,4}  {TextoVistaPrevia.Linea(todas[i])}";
        listaVistaPrevia.Rellenar(vista);

        etiquetaArchivo.Text = $"{Path.GetFileName(ruta)} · {todas.Length} líneas";
        botonProcesar.Enabled = todas.Length > 0;
        LimpiarCanales();
        ClasificacionInvalidada?.Invoke();
    }

    // ── Fase 2 ───────────────────────────────────────────────

    /// <summary>Fase 2: clasifica las líneas cargadas en las 3 colas de canal.</summary>
    internal void Clasificar()
    {
        if (lineas == null) return;

        Cursor = Cursors.WaitCursor;
        ResultadoClasificacion resultado = ClasificadorCanales.ChannelEnqueuer(contenido!);
        Cursor = Cursors.Default;

        MostrarCanal(tituloCanal1, listaCanal1, "Canal 1", resultado.Canal1);
        MostrarCanal(tituloCanal2, listaCanal2, "Canal 2", resultado.Canal2);
        MostrarCanal(tituloCanal3, listaCanal3, "Canal 3", resultado.Canal3);

        int descartadas = resultado.Errores.Cantidad;
        etiquetaResumen.Text = $"{resultado.TotalRegistros} registros clasificados"
            + (descartadas > 0 ? $" · {descartadas} líneas descartadas" : "");

        if (descartadas > 0) AvisarErrores(resultado.Errores);

        ClasificacionTerminada?.Invoke(resultado);
    }

    private static void MostrarCanal(Label titulo, ListaHud lista, string nombre, ColaConBicola<Registro> cola)
    {
        // Recorrer() copia sin desencolar: la cola llega intacta a la Fase 3.
        Registro[] registros = cola.Recorrer();
        var lineasCanal = new string[registros.Length];
        for (int i = 0; i < registros.Length; i++) lineasCanal[i] = registros[i].ToString();
        lista.Rellenar(lineasCanal);
        titulo.Text = $"{nombre} · {registros.Length} en cola";
    }

    private void AvisarErrores(ColaConBicola<string> errores)
    {
        string[] todos = errores.Recorrer();
        const int maximo = 10;
        string detalle = "";
        for (int i = 0; i < todos.Length && i < maximo; i++) detalle += "\n• " + todos[i];
        if (todos.Length > maximo) detalle += $"\n… y {todos.Length - maximo} más.";

        MessageBox.Show(this, $"Se descartaron {todos.Length} líneas que no tienen el formato (Id)[Canal]<Operación>{{Payload}}:{detalle}",
            "Líneas descartadas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void LimpiarCanales()
    {
        listaCanal1.Vaciar();
        listaCanal2.Vaciar();
        listaCanal3.Vaciar();
        tituloCanal1.Text = "Canal 1";
        tituloCanal2.Text = "Canal 2";
        tituloCanal3.Text = "Canal 3";
        etiquetaResumen.Text = "";
    }
}
