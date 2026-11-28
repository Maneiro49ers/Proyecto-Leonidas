using System;
using Leonida.App.Modulos.Portada.Modelos;
using Leonida.App.Modulos.Portada.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Modulos.Portada;

internal static class PruebasPortada
{
    [Prueba]
    private static void Sintetizador_GeneraUnWavPcmValido()
    {
        byte[] wav = SintetizadorSynthwave.GenerarWav();

        Afirmar.Igual("RIFF", System.Text.Encoding.ASCII.GetString(wav, 0, 4), "cabecera:");
        Afirmar.Igual("WAVE", System.Text.Encoding.ASCII.GetString(wav, 8, 4), "formato:");
        Afirmar.Igual("data", System.Text.Encoding.ASCII.GetString(wav, 36, 4), "bloque de datos:");
        Afirmar.Igual((short)1, BitConverter.ToInt16(wav, 20), "PCM:");
        Afirmar.Igual((short)1, BitConverter.ToInt16(wav, 22), "mono:");
        Afirmar.Igual((short)16, BitConverter.ToInt16(wav, 34), "bits por muestra:");

        int bytesDatos = BitConverter.ToInt32(wav, 40);
        Afirmar.Igual(wav.Length - 44, bytesDatos, "tamaño del bloque de datos:");
        Afirmar.Igual(wav.Length - 8, BitConverter.ToInt32(wav, 4), "tamaño RIFF:");

        double segundos = bytesDatos / 2.0 / BitConverter.ToInt32(wav, 24);
        Afirmar.Verdadero(segundos > 15 && segundos < 30, $"duración inesperada: {segundos:F1} s");
    }

    [Prueba]
    private static void Sintetizador_NoEsSilencioNiSatura()
    {
        byte[] wav = SintetizadorSynthwave.GenerarWav();
        int pico = 0;
        for (int i = 44; i + 1 < wav.Length; i += 2) pico = Math.Max(pico, Math.Abs((int)BitConverter.ToInt16(wav, i)));

        Afirmar.Verdadero(pico > 8000, $"debe sonar (pico {pico})");
        Afirmar.Verdadero(pico < 20000, $"no debe sonar al máximo (pico {pico})");
    }

    [Prueba]
    private static void Sintetizador_EsDeterminista()
    {
        byte[] a = SintetizadorSynthwave.GenerarWav();
        byte[] b = SintetizadorSynthwave.GenerarWav();
        Afirmar.Secuencia(a, b);
    }

    [Prueba]
    private static void Portada_TieneIntegrantesYSeccion()
    {
        Afirmar.Verdadero(DatosEquipo.Integrantes.Length > 0, "al menos un integrante");
        Afirmar.Verdadero(DatosEquipo.Seccion.Length > 0, "sección");
    }
}
