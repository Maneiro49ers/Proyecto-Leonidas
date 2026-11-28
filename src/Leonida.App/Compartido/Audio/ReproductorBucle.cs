using System;
using System.IO;
using System.Media;

namespace Leonida.App.Compartido.Audio;

/// <summary>
/// Reproduce un WAV en bucle con <see cref="SoundPlayer"/> (nativo de .NET, suena en su propio hilo sin
/// bloquear la GUI). Lo usan la música de la portada y el audio del expediente.
/// Hay que llamar a <see cref="Detener"/> al terminar y al cerrar el formulario.
/// </summary>
internal sealed class ReproductorBucle : IDisposable
{
    private SoundPlayer? player;
    private MemoryStream? stream;

    public bool Reproduciendo => player != null;

    /// <summary>Detiene lo que suene y reproduce <paramref name="wav"/> en bucle. Toma posesión del stream.</summary>
    /// <exception cref="FormatException">Si los datos no son un WAV que SoundPlayer pueda cargar.</exception>
    public void Iniciar(MemoryStream wav)
    {
        Detener();
        var nuevo = new SoundPlayer(wav);
        try
        {
            nuevo.Load();        // valida el formato antes de reproducir
            nuevo.PlayLooping();
        }
        catch (InvalidOperationException e)
        {
            nuevo.Dispose();
            wav.Dispose();
            throw new FormatException("el audio no es un WAV que se pueda reproducir: " + e.Message, e);
        }
        player = nuevo;
        stream = wav;
    }

    /// <summary>Detiene el bucle y libera el reproductor y el stream. Se puede llamar aunque no suene nada.</summary>
    public void Detener()
    {
        if (player != null)
        {
            player.Stop();
            player.Dispose();
            player = null;
        }
        stream?.Dispose();
        stream = null;
    }

    public void Dispose()
    {
        Detener();
    }
}
