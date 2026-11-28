using System;
using System.IO;

namespace Leonida.App.Modulos.Portada.Servicios;

/// <summary>
/// Genera por código una música de fondo original estilo «synthwave» (sin archivos, sin descargas, sin derechos
/// de terceros): pad, bajo, arpegio con eco y batería sobre la progresión Am – F – C – G a 92 BPM.
/// El resultado es un WAV de 16 bits mono, pensado para <c>SoundPlayer.PlayLooping()</c>.
/// </summary>
internal static class SintetizadorSynthwave
{
    private const int FrecuenciaMuestreo = 22050;
    private const double Bpm = 92.0;
    private const int Compases = 8;            // 4 acordes × 2 compases
    private const double PicoFinal = 0.42;     // volumen máximo (SoundPlayer no tiene control de volumen)

    private enum Forma { Seno, Sierra, Triangulo, Mixta }

    // Raíz del bajo (MIDI) y notas del acorde para cada uno de los 4 acordes: Am, F, C, G.
    private static readonly int[] Raices = { 45, 41, 48, 43 };
    private static readonly int[][] Acordes =
    {
        new[] { 57, 60, 64, 69 },
        new[] { 57, 60, 65, 69 },
        new[] { 60, 64, 67, 72 },
        new[] { 59, 62, 67, 71 },
    };
    private static readonly int[] PatronBajo = { 0, 0, 12, 0, 0, 7, 12, 0 };
    private static readonly int[] PatronArpegio = { 0, 1, 2, 3, 2, 1, 2, 1 };

    /// <summary>Genera el WAV completo (≈ 21 s, 16 bits, 22 050 Hz, mono). Siempre da el mismo resultado.</summary>
    public static byte[] GenerarWav()
    {
        double pulso = 60.0 / Bpm;
        double compas = pulso * 4.0;
        double corchea = pulso / 2.0;
        double semicorchea = pulso / 4.0;
        int total = (int)(compas * Compases * FrecuenciaMuestreo);

        var mezcla = new float[total];
        var arpegio = new float[total];
        var ruido = new Random(1234);

        for (int c = 0; c < Compases; c++)
        {
            int acorde = c / 2;
            double inicio = c * compas;
            int[] notas = Acordes[acorde];

            // Pad: tres notas del acorde, dos voces ligeramente desafinadas, con ataque y liberación lentos.
            for (int n = 0; n < 3; n++)
            {
                double f = Frecuencia(notas[n]);
                Nota(mezcla, inicio, compas, f * 0.997, 0.032, Forma.Mixta, 0.55, 0.60, 0.0);
                Nota(mezcla, inicio, compas, f * 1.004, 0.032, Forma.Triangulo, 0.55, 0.60, 0.0);
            }

            // Bajo en corcheas.
            for (int k = 0; k < 8; k++)
                Nota(mezcla, inicio + k * corchea, corchea * 0.92, Frecuencia(Raices[acorde] + PatronBajo[k]),
                    0.20, Forma.Mixta, 0.004, 0.03, 3.5);

            // Arpegio en semicorcheas (va a su propio búfer para aplicarle el eco).
            for (int k = 0; k < 16; k++)
            {
                int tono = notas[PatronArpegio[k % 8]];
                Nota(arpegio, inicio + k * semicorchea, semicorchea * 1.5, Frecuencia(tono),
                    0.070, Forma.Sierra, 0.003, 0.05, 9.0);
            }

            // Batería: bombo en cada pulso, caja en el 2 y el 4, platillo en los contratiempos.
            for (int b = 0; b < 4; b++)
            {
                Bombo(mezcla, inicio + b * pulso);
                if (b == 1 || b == 3) Caja(mezcla, inicio + b * pulso, ruido);
                Platillo(mezcla, inicio + b * pulso + corchea, ruido);
            }
        }

        // Eco del arpegio. Es circular: lo que se sale por el final entra por el principio y el bucle no tiene corte.
        int retardo = (int)(pulso * 0.75 * FrecuenciaMuestreo);
        for (int i = 0; i < total; i++)
        {
            int a = ((i - retardo) % total + total) % total;
            int b = ((i - 2 * retardo) % total + total) % total;
            mezcla[i] += arpegio[i] + 0.38f * arpegio[a] + 0.16f * arpegio[b];
        }

        return EmpaquetarWav(mezcla);
    }

    // ── Instrumentos ─────────────────────────────────────────

    /// <summary>
    /// Suma una nota al búfer. Envolvente: ataque lineal, caída exponencial y liberación lineal al final.
    /// Las muestras que pasan del final del búfer vuelven al principio (bucle sin cortes).
    /// </summary>
    private static void Nota(float[] destino, double inicio, double duracion, double frecuencia, double amplitud,
        Forma forma, double ataque, double liberacion, double caida)
    {
        int total = destino.Length;
        int desde = (int)(inicio * FrecuenciaMuestreo);
        int cantidad = (int)(duracion * FrecuenciaMuestreo);

        for (int k = 0; k < cantidad; k++)
        {
            double t = (double)k / FrecuenciaMuestreo;
            double envolvente = Math.Min(1.0, t / ataque);
            double restante = duracion - t;
            if (restante < liberacion) envolvente *= Math.Max(0.0, restante / liberacion);
            if (caida > 0.0) envolvente *= Math.Exp(-caida * t);

            double fase = frecuencia * t;
            destino[(desde + k) % total] += (float)(Onda(forma, fase) * envolvente * amplitud);
        }
    }

    private static void Bombo(float[] destino, double inicio)
    {
        int total = destino.Length;
        int desde = (int)(inicio * FrecuenciaMuestreo);
        int cantidad = (int)(0.28 * FrecuenciaMuestreo);
        double fase = 0.0;
        for (int k = 0; k < cantidad; k++)
        {
            double t = (double)k / FrecuenciaMuestreo;
            double frecuencia = 45.0 + 95.0 * Math.Exp(-t * 28.0);   // el tono baja rápido: el «golpe»
            fase += 2.0 * Math.PI * frecuencia / FrecuenciaMuestreo;
            destino[(desde + k) % total] += (float)(Math.Sin(fase) * Math.Exp(-t * 9.0) * 0.48);
        }
    }

    private static void Caja(float[] destino, double inicio, Random ruido)
    {
        int total = destino.Length;
        int desde = (int)(inicio * FrecuenciaMuestreo);
        int cantidad = (int)(0.20 * FrecuenciaMuestreo);
        for (int k = 0; k < cantidad; k++)
        {
            double t = (double)k / FrecuenciaMuestreo;
            double cuerpo = Math.Sin(2.0 * Math.PI * 190.0 * t) * Math.Exp(-t * 32.0) * 0.14;
            double soplo = (ruido.NextDouble() * 2.0 - 1.0) * Math.Exp(-t * 22.0) * 0.26;
            destino[(desde + k) % total] += (float)(cuerpo + soplo);
        }
    }

    private static void Platillo(float[] destino, double inicio, Random ruido)
    {
        int total = destino.Length;
        int desde = (int)(inicio * FrecuenciaMuestreo);
        int cantidad = (int)(0.06 * FrecuenciaMuestreo);
        double anterior = 0.0;
        for (int k = 0; k < cantidad; k++)
        {
            double t = (double)k / FrecuenciaMuestreo;
            double actual = ruido.NextDouble() * 2.0 - 1.0;
            double agudo = actual - anterior;                       // diferencia = filtro de agudos
            anterior = actual;
            destino[(desde + k) % total] += (float)(agudo * Math.Exp(-t * 85.0) * 0.07);
        }
    }

    // ── Ondas y formato ──────────────────────────────────────

    private static double Onda(Forma forma, double fase)
    {
        double sierra = 2.0 * (fase - Math.Floor(fase)) - 1.0;
        switch (forma)
        {
            case Forma.Seno: return Math.Sin(2.0 * Math.PI * fase);
            case Forma.Sierra: return sierra;
            case Forma.Triangulo: return 2.0 * Math.Abs(sierra) - 1.0;
            default: return 0.6 * Math.Sin(2.0 * Math.PI * fase) + 0.4 * sierra;
        }
    }

    private static double Frecuencia(int midi)
    {
        return 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);
    }

    /// <summary>Limita suavemente los picos, normaliza el volumen y escribe el WAV de 16 bits.</summary>
    private static byte[] EmpaquetarWav(float[] muestras)
    {
        int total = muestras.Length;
        double pico = 0.0;
        for (int i = 0; i < total; i++)
        {
            muestras[i] = (float)Math.Tanh(muestras[i] * 1.4);
            pico = Math.Max(pico, Math.Abs(muestras[i]));
        }
        double escala = pico > 0.0 ? PicoFinal / pico : 0.0;

        int bytesDatos = total * 2;
        using var memoria = new MemoryStream(44 + bytesDatos);
        using var escritor = new BinaryWriter(memoria);
        escritor.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
        escritor.Write(36 + bytesDatos);
        escritor.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E', (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
        escritor.Write(16);                          // tamaño del bloque fmt
        escritor.Write((short)1);                    // PCM
        escritor.Write((short)1);                    // mono
        escritor.Write(FrecuenciaMuestreo);
        escritor.Write(FrecuenciaMuestreo * 2);      // bytes por segundo
        escritor.Write((short)2);                    // bytes por muestra
        escritor.Write((short)16);                   // bits por muestra
        escritor.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
        escritor.Write(bytesDatos);
        for (int i = 0; i < total; i++)
            escritor.Write((short)Math.Round(muestras[i] * escala * short.MaxValue));
        escritor.Flush();
        return memoria.ToArray();
    }
}
