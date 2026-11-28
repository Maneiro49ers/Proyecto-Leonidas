using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Leonida.App.Aplicacion;
using Leonida.App.Compartido.Utils;

namespace Leonida.Pruebas.Infraestructura;

/// <summary>
/// Genera imágenes PNG de las pantallas para revisar el aspecto sin abrir la app a mano.
/// La ventana se crea fuera de la pantalla (no se ve), sin audio y sin enviar teclas ni clics:
/// los pasos se hacen llamando directamente a los métodos de cada pantalla.
/// Uso: dotnet run --project pruebas/Leonida.Pruebas -- --capturas [carpeta]
/// </summary>
internal static class CapturaPantallas
{
    public static int Generar(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        OpcionesApp.SinAudio = true;

        int resultado = 1;
        var hilo = new Thread(() => resultado = GenerarEnHiloUi(Path.GetFullPath(carpeta)));
        hilo.SetApartmentState(ApartmentState.STA);
        hilo.Start();
        hilo.Join();
        return resultado;
    }

    private static int GenerarEnHiloUi(string carpeta)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var form = new FormPrincipal
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-32000, -32000),
            ShowInTaskbar = false,
            Size = new Size(1180, 780),
        };
        form.Show();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "1-portada.png"));

        form.IrAFases();
        Refrescar();
        form.Recepcion!.CargarDesdeRuta(Repositorio.ArchivoParaCapturas());
        form.Recepcion.Clasificar();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "2-recepcion.png"));

        form.SeleccionarPestana(1);
        form.Despacho!.Despachar();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "3-despacho.png"));
        form.Despacho.DestruirConfirmado(); // como si el usuario hubiera respondido «Sí»
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "3b-reporte-destruccion.png"));

        form.SeleccionarPestana(2);
        form.Expediente!.Ensamblar();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "4-expediente.png"));

        form.Expediente.Navegar(Keys.Right);
        form.Expediente.Navegar(Keys.Right);
        form.Expediente.Navegar(Keys.Right);
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "5-expediente-pagina4.png"));

        // Botón «Volver a la portada» del encabezado: sale a la portada y regresa conservando lo procesado.
        form.IrAPortada();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "6-vuelta-a-la-portada.png"));
        form.IrAFases();
        Refrescar();
        Guardar(form, Path.Combine(carpeta, "7-regreso-a-las-fases.png"));

        form.Close();
        Console.WriteLine($"Capturas guardadas en {carpeta}");
        return 0;
    }

    private static void Refrescar()
    {
        for (int i = 0; i < 4; i++)
        {
            Application.DoEvents();
            Thread.Sleep(60);
        }
    }

    private static void Guardar(Form form, string ruta)
    {
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(ruta, System.Drawing.Imaging.ImageFormat.Png);
    }
}
