using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Leonida.App.Compartido.Audio;

/// <summary>
/// Reproduce MP3 (o WAV) en bucle con la librería nativa de Windows <c>winmm.dll</c> (MCI), como indica la
/// guía oficial del proyecto: el audio se escribe a un archivo temporal y se abre con <c>type mpegvideo</c>.
/// Suena en segundo plano sin bloquear la GUI. Hay que llamar a <see cref="Detener"/> al cerrar la ventana.
/// </summary>
internal sealed class ReproductorMci : IDisposable
{
    private const string Alias = "leonida_bgm";

    private bool abierto;
    private bool pausado;
    private string? archivoTemporal;

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string comando, StringBuilder? respuesta, int tamañoRespuesta, IntPtr ventana);

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern bool mciGetErrorString(int error, StringBuilder texto, int tamañoTexto);

    public bool Reproduciendo => abierto && !pausado;
    public bool Pausado => abierto && pausado;

    /// <summary>Detiene lo que suene y reproduce <paramref name="datos"/> en bucle.</summary>
    /// <param name="datos">Bytes de un MP3 o un WAV.</param>
    /// <param name="extension">«.mp3» o «.wav»: MCI reconoce el formato por la extensión del archivo.</param>
    /// <exception cref="FormatException">Si no se puede preparar o reproducir el audio.</exception>
    public void Iniciar(byte[] datos, string extension)
    {
        Detener();
        archivoTemporal = EscribirTemporal(datos, extension, "audio_bgm");
        try
        {
            Ejecutar($"open \"{archivoTemporal}\" type mpegvideo alias {Alias}");
            abierto = true;
            pausado = false;
            Ejecutar($"play {Alias} repeat");
        }
        catch (FormatException)
        {
            Detener();
            throw;
        }
    }

    /// <summary>Suspende la reproducción sin cerrar el dispositivo ni perder la posición.</summary>
    public void Pausar()
    {
        if (!abierto || pausado) return;
        Ejecutar($"pause {Alias}");
        pausado = true;
    }

    /// <summary>Reanuda una reproducción suspendida desde su posición actual.</summary>
    public void Reanudar()
    {
        if (!abierto || !pausado) return;
        Ejecutar($"resume {Alias}");
        pausado = false;
    }

    /// <summary>Cierra el audio y borra el archivo temporal. Se puede llamar aunque no suene nada.</summary>
    public void Detener()
    {
        if (abierto)
        {
            mciSendString($"close {Alias}", null, 0, IntPtr.Zero);
            abierto = false;
        }
        pausado = false;
        BorrarSilencioso(archivoTemporal);
        archivoTemporal = null;
    }

    public void Dispose()
    {
        Detener();
    }

    /// <summary>
    /// Abre el audio, pregunta su duración y lo cierra <b>sin reproducirlo</b>. Sirve para comprobar que
    /// Windows entiende el archivo (p. ej. en las pruebas automáticas, sin hacer ruido).
    /// </summary>
    /// <returns>Duración en milisegundos.</returns>
    /// <exception cref="FormatException">Si Windows no puede abrir el audio.</exception>
    public static int DuracionMs(byte[] datos, string extension)
    {
        const string alias = "leonida_prueba";
        string ruta = EscribirTemporal(datos, extension, "audio_prueba");
        try
        {
            Ejecutar($"open \"{ruta}\" type mpegvideo alias {alias}");
            try
            {
                var respuesta = new StringBuilder(64);
                int error = mciSendString($"status {alias} length", respuesta, respuesta.Capacity, IntPtr.Zero);
                if (error != 0) throw new FormatException(TextoDeError(error));
                return int.TryParse(respuesta.ToString(), out int milisegundos) ? milisegundos : 0;
            }
            finally
            {
                mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            }
        }
        finally
        {
            BorrarSilencioso(ruta);
        }
    }

    private static void Ejecutar(string comando)
    {
        int error = mciSendString(comando, null, 0, IntPtr.Zero);
        if (error != 0) throw new FormatException(TextoDeError(error));
    }

    private static string TextoDeError(int error)
    {
        var texto = new StringBuilder(256);
        return mciGetErrorString(error, texto, texto.Capacity)
            ? "el audio no se pudo reproducir: " + texto
            : $"el audio no se pudo reproducir (error MCI {error})";
    }

    private static string EscribirTemporal(byte[] datos, string extension, string nombre)
    {
        string ruta = Path.Combine(Path.GetTempPath(), "leonida_" + nombre + extension);
        try
        {
            File.WriteAllBytes(ruta, datos);
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            throw new FormatException("no se pudo guardar el audio temporal: " + e.Message, e);
        }
        return ruta;
    }

    private static void BorrarSilencioso(string? ruta)
    {
        if (ruta == null) return;
        try
        {
            File.Delete(ruta);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
