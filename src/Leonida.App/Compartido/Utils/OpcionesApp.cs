using System;

namespace Leonida.App.Compartido.Utils;

/// <summary>Opciones globales de ejecución.</summary>
internal static class OpcionesApp
{
    /// <summary>
    /// <c>true</c> = no reproducir ningún audio (música de la portada ni audio del expediente).
    /// También se activa con la variable de entorno LEONIDA_SIN_AUDIO=1.
    /// </summary>
    public static bool SinAudio { get; set; } = Environment.GetEnvironmentVariable("LEONIDA_SIN_AUDIO") == "1";
}
