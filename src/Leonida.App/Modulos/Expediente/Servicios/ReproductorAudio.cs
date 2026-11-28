using System;
using Leonida.App.Compartido.Audio;

namespace Leonida.App.Modulos.Expediente.Servicios;

/// <summary>
/// Audio de fondo de la Fase 6: decodifica el Base64 del expediente (un MP3 en el archivo oficial) y lo
/// reproduce en bucle con <c>winmm.dll</c> (vía <see cref="ReproductorMci"/>), como indica la guía del proyecto.
/// Hay que llamar a <see cref="Detener"/> al cerrar el formulario.
/// </summary>
internal sealed class ReproductorAudio : IDisposable
{
    private readonly ReproductorMci mci = new();

    public bool Reproduciendo => mci.Reproduciendo;
    public bool Pausado => mci.Pausado;

    /// <summary>Detiene lo que esté sonando y empieza a reproducir <paramref name="audioBase64"/> en bucle.</summary>
    /// <exception cref="FormatException">Si no es Base64, no es MP3 ni WAV, o Windows no lo puede reproducir.</exception>
    public void Iniciar(string audioBase64)
    {
        byte[] datos = Decodificar(audioBase64, out string extension);
        mci.Iniciar(datos, extension);
    }

    /// <summary>Suspende la música sin cerrar el archivo temporal.</summary>
    public void Pausar()
    {
        mci.Pausar();
    }

    /// <summary>Reanuda la música desde el punto en que quedó suspendida.</summary>
    public void Reanudar()
    {
        mci.Reanudar();
    }

    /// <summary>Detiene el bucle y libera el audio. Se puede llamar aunque no suene nada.</summary>
    public void Detener()
    {
        mci.Detener();
    }

    public void Dispose()
    {
        mci.Dispose();
    }

    /// <summary>Base64 → bytes del audio, reconociendo el formato por su cabecera.</summary>
    /// <param name="extension">«.mp3» o «.wav» según el formato detectado.</param>
    /// <exception cref="FormatException">Si no es Base64 o no es MP3 ni WAV.</exception>
    public static byte[] Decodificar(string audioBase64, out string extension)
    {
        byte[] bytes = Convert.FromBase64String(audioBase64); // lanza FormatException si no es Base64
        if (EsWav(bytes))
        {
            extension = ".wav";
            return bytes;
        }
        if (EsMp3(bytes))
        {
            extension = ".mp3";
            return bytes;
        }
        throw new FormatException("el audio no es MP3 ni WAV");
    }

    private static bool EsWav(byte[] b)
    {
        return b.Length >= 12
            && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
            && b[8] == 'W' && b[9] == 'A' && b[10] == 'V' && b[11] == 'E';
    }

    /// <summary>MP3 con etiqueta ID3 al inicio, o directamente con la sincronía de trama (11 bits a 1).</summary>
    private static bool EsMp3(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 'I' && b[1] == 'D' && b[2] == '3') return true;
        return b.Length >= 2 && b[0] == 0xFF && (b[1] & 0xE0) == 0xE0;
    }
}
