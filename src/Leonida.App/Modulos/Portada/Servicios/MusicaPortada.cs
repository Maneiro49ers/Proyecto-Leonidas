using System;
using System.IO;
using Leonida.App.Compartido.Audio;
using Leonida.App.Compartido.Utils;

namespace Leonida.App.Modulos.Portada.Servicios;

/// <summary>Música de fondo de la portada: la sintetiza al iniciar y la reproduce en bucle hasta detenerla.</summary>
internal sealed class MusicaPortada : IDisposable
{
    private readonly ReproductorBucle bucle = new();

    public bool Sonando => bucle.Reproduciendo;

    /// <summary>Empieza a sonar. Devuelve <c>false</c> si el audio está desactivado o no se pudo reproducir.</summary>
    public bool Iniciar()
    {
        if (OpcionesApp.SinAudio) return false;
        try
        {
            bucle.Iniciar(new MemoryStream(SintetizadorSynthwave.GenerarWav()));
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public void Detener()
    {
        bucle.Detener();
    }

    public void Dispose()
    {
        bucle.Dispose();
    }
}
