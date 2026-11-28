using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Leonida.App.Compartido.Audio;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Expediente.Modelos;
using Leonida.App.Modulos.Expediente.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Modulos.Expediente;

internal static class PruebasExpediente
{
    // ── Ayudas ───────────────────────────────────────────────

    /// <summary>PNG de 4×4 de un color, en Base64.</summary>
    private static string PngBase64(Color color)
    {
        using var bmp = new Bitmap(4, 4);
        using (Graphics g = Graphics.FromImage(bmp)) g.Clear(color);
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        return Convert.ToBase64String(ms.ToArray());
    }

    private static ColaConBicola<Registro> Cola(params Registro[] registros)
    {
        var cola = new ColaConBicola<Registro>();
        foreach (Registro r in registros) cola.Encolar(r);
        return cola;
    }

    private static Registro R(int id, string operacion, string payload) => new(id, 1, operacion, payload);

    private static Color ColorDe(Image? imagen) => ((Bitmap)imagen!).GetPixel(0, 0);

    // ── Descifrado ───────────────────────────────────────────

    [Prueba]
    private static void Descifrar_InvierteElTexto()
    {
        Afirmar.Igual("Página 1: hola", ConstructorHistorias.Descifrar("aloh :1 anigáP"));
        Afirmar.Igual("", ConstructorHistorias.Descifrar(""));
    }

    // ── Fase 5: StoryBuilder ─────────────────────────────────

    [Prueba]
    private static void Construir_SoloTextoCreaPaginas_ConLaImagenVigente()
    {
        var cola = Cola(
            R(1, Operaciones.Audio, "QUFB"),
            R(2, Operaciones.Imagen, PngBase64(Color.Red)),
            R(3, Operaciones.Texto, "onu"),
            R(4, Operaciones.Texto, "sod"),
            R(5, Operaciones.Imagen, PngBase64(Color.Blue)),
            R(6, Operaciones.Texto, "sert"));

        ResultadoExpediente r = ConstructorHistorias.StoryBuilder(cola);
        Pagina[] paginas = r.Paginas.Recorrer();

        Afirmar.Igual(3, paginas.Length, "solo los 3 TEXTO crean páginas:");
        Afirmar.Igual("uno", paginas[0].Descripcion);
        Afirmar.Igual("dos", paginas[1].Descripcion);
        Afirmar.Igual("tres", paginas[2].Descripcion);
        Afirmar.Secuencia(new[] { 1, 2, 3 }, new[] { paginas[0].Numero, paginas[1].Numero, paginas[2].Numero });

        Afirmar.Igual(Color.Red.ToArgb(), ColorDe(paginas[0].Imagen).ToArgb(), "página 1:");
        Afirmar.Verdadero(ReferenceEquals(paginas[0].Imagen, paginas[1].Imagen), "la página 2 hereda la misma imagen");
        Afirmar.Igual(Color.Blue.ToArgb(), ColorDe(paginas[2].Imagen).ToArgb(), "página 3:");

        Afirmar.Igual("QUFB", r.AudioBase64);
        Afirmar.Verdadero(cola.EstaVacia(), "colaGuardado queda vacía");
        Afirmar.Verdadero(r.Advertencias.EstaVacia());
    }

    [Prueba]
    private static void Construir_TextoAntesDeCualquierImagen_QuedaSinImagen()
    {
        ResultadoExpediente r = ConstructorHistorias.StoryBuilder(Cola(R(1, Operaciones.Texto, "aloh")));
        Afirmar.Nulo(r.Paginas.VerFrente()!.Imagen, "Imagen");
        Afirmar.Igual("", r.AudioBase64, "sin AUDIO el audio queda vacío:");
    }

    [Prueba]
    private static void Construir_VariosAudio_GanaElUltimo()
    {
        ResultadoExpediente r = ConstructorHistorias.StoryBuilder(Cola(R(1, Operaciones.Audio, "AAAA"), R(2, Operaciones.Audio, "BBBB")));
        Afirmar.Igual("BBBB", r.AudioBase64);
        Afirmar.Verdadero(r.Paginas.EstaVacia(), "AUDIO no crea páginas");
    }

    [Prueba]
    private static void Construir_ImagenInvalida_SeAdvierteYSeConservaLaAnterior()
    {
        ResultadoExpediente r = ConstructorHistorias.StoryBuilder(Cola(
            R(1, Operaciones.Imagen, PngBase64(Color.Green)),
            R(2, Operaciones.Imagen, "esto no es base64!!"),
            R(3, Operaciones.Imagen, Convert.ToBase64String(new byte[] { 1, 2, 3 })),
            R(4, Operaciones.Texto, "a")));

        Afirmar.Igual(2, r.Advertencias.Cantidad, "dos imágenes inválidas:");
        Afirmar.Igual(Color.Green.ToArgb(), ColorDe(r.Paginas.VerFrente()!.Imagen).ToArgb());
    }

    [Prueba]
    private static void Construir_ColaVacia_SinPaginas()
    {
        ResultadoExpediente r = ConstructorHistorias.StoryBuilder(new ColaConBicola<Registro>());
        Afirmar.Verdadero(r.Paginas.EstaVacia());
    }

    // ── Fase 6: carrusel ─────────────────────────────────────

    private static Carrusel CarruselDe(int paginas)
    {
        var bicola = new Bicola<Pagina>();
        for (int i = 1; i <= paginas; i++) bicola.InsertarFinal(new Pagina(i, null, "p" + i));
        return new Carrusel(bicola);
    }

    [Prueba]
    private static void Carrusel_Siguiente_DaLaVueltaCompleta()
    {
        Carrusel c = CarruselDe(3);
        Afirmar.Igual(1, c.Actual!.Numero);
        Afirmar.Igual(2, c.Siguiente()!.Numero);
        Afirmar.Igual(3, c.Siguiente()!.Numero);
        Afirmar.Igual(1, c.Siguiente()!.Numero, "después de la última vuelve a la primera:");
        Afirmar.Igual(3, c.Total, "rotar no pierde páginas:");
    }

    [Prueba]
    private static void Carrusel_Anterior_DesdeLaPrimeraVaALaUltima()
    {
        Carrusel c = CarruselDe(3);
        Afirmar.Igual(3, c.Anterior()!.Numero);
        Afirmar.Igual(2, c.Anterior()!.Numero);
        Afirmar.Igual(3, c.Siguiente()!.Numero, "Siguiente deshace Anterior:");
    }

    [Prueba]
    private static void Carrusel_UnaPagina_SeQuedaEnElla()
    {
        Carrusel c = CarruselDe(1);
        Afirmar.Igual(1, c.Siguiente()!.Numero);
        Afirmar.Igual(1, c.Anterior()!.Numero);
    }

    [Prueba]
    private static void Carrusel_SinPaginas_NoSeRompe()
    {
        Carrusel c = CarruselDe(0);
        Afirmar.Nulo(c.Actual, "Actual");
        Afirmar.Nulo(c.Siguiente(), "Siguiente");
        Afirmar.Nulo(c.Anterior(), "Anterior");
    }

    // ── Audio (nunca se reproduce: solo se decodifica y se pregunta a Windows) ──

    /// <summary>WAV PCM de 8 kHz, 8 bits, mono, en silencio.</summary>
    private static byte[] WavSilencio(int segundos)
    {
        int muestras = 8000 * segundos;
        var wav = new byte[44 + muestras];
        "RIFF"u8.CopyTo(wav);
        BitConverter.GetBytes(36 + muestras).CopyTo(wav, 4);
        "WAVEfmt "u8.CopyTo(wav.AsSpan(8));
        BitConverter.GetBytes(16).CopyTo(wav, 16);
        BitConverter.GetBytes((short)1).CopyTo(wav, 20);   // PCM
        BitConverter.GetBytes((short)1).CopyTo(wav, 22);   // mono
        BitConverter.GetBytes(8000).CopyTo(wav, 24);
        BitConverter.GetBytes(8000).CopyTo(wav, 28);
        BitConverter.GetBytes((short)1).CopyTo(wav, 32);
        BitConverter.GetBytes((short)8).CopyTo(wav, 34);
        "data"u8.CopyTo(wav.AsSpan(36));
        BitConverter.GetBytes(muestras).CopyTo(wav, 40);
        for (int i = 44; i < wav.Length; i++) wav[i] = 128; // 128 = silencio en PCM de 8 bits
        return wav;
    }

    /// <summary>
    /// MP3 válido de silencio hecho a mano: tramas MPEG-1 Layer III de 128 kbps y 44,1 kHz
    /// (cabecera FF FB 90 00, 417 bytes por trama, cuerpo en ceros = silencio), unos 0,5 s.
    /// </summary>
    private static byte[] Mp3Silencio(int tramas = 20)
    {
        var mp3 = new byte[417 * tramas];
        for (int t = 0; t < tramas; t++)
        {
            mp3[t * 417] = 0xFF;
            mp3[t * 417 + 1] = 0xFB;
            mp3[t * 417 + 2] = 0x90;
            mp3[t * 417 + 3] = 0x00;
        }
        return mp3;
    }

    [Prueba]
    private static void Decodificar_ReconoceWavYMp3PorSuCabecera()
    {
        byte[] wav = ReproductorAudio.Decodificar(Convert.ToBase64String(WavSilencio(1)), out string extWav);
        Afirmar.Igual(".wav", extWav);
        Afirmar.Igual(8044, wav.Length, "bytes del WAV:");

        ReproductorAudio.Decodificar(Convert.ToBase64String(Mp3Silencio()), out string extMp3);
        Afirmar.Igual(".mp3", extMp3, "trama MP3 sin etiqueta:");

        var conEtiqueta = new byte[] { (byte)'I', (byte)'D', (byte)'3', 3, 0, 0, 0, 0, 0, 0 };
        ReproductorAudio.Decodificar(Convert.ToBase64String(conEtiqueta), out string extId3);
        Afirmar.Igual(".mp3", extId3, "MP3 con etiqueta ID3:");
    }

    [Prueba]
    private static void Decodificar_DatosInvalidos_LanzaFormatException()
    {
        Afirmar.Lanza<FormatException>(() => ReproductorAudio.Decodificar("no es base64!!", out _));
        Afirmar.Lanza<FormatException>(() => ReproductorAudio.Decodificar(PngBase64(Color.Red), out _));
        Afirmar.Lanza<FormatException>(() => ReproductorAudio.Decodificar("", out _));
    }

    [Prueba]
    private static void Mci_WindowsEntiendeElWav_YSuDuracionEsLaEsperada()
    {
        byte[] wav = WavSilencio(2);
        int ms = HiloSta.Calcular(() => ReproductorMci.DuracionMs(wav, ".wav"));
        Afirmar.Verdadero(ms >= 1900 && ms <= 2100, $"un WAV de 2 s debe durar ≈ 2000 ms, dio {ms}");
    }

    [Prueba]
    private static void Mci_WindowsEntiendeElMp3_YSuDuracionEsLaEsperada()
    {
        byte[] mp3 = Mp3Silencio();
        int ms = HiloSta.Calcular(() => ReproductorMci.DuracionMs(mp3, ".mp3"));
        Afirmar.Verdadero(ms >= 300 && ms <= 900, $"20 tramas MP3 deben durar ≈ 520 ms, dio {ms}");
    }

    [Prueba]
    private static void Mci_ArchivoQueNoEsAudio_LanzaFormatException()
    {
        byte[] basura = "esto no es audio"u8.ToArray();
        Afirmar.Lanza<FormatException>(() => HiloSta.Ejecutar(() => ReproductorMci.DuracionMs(basura, ".mp3")));
    }

    [Prueba]
    private static void Mci_IniciarYDetener_ReproduceEnBucleYLiberaElArchivoTemporal()
    {
        // El MP3 es de silencio: se ejercita «play repeat» y «close» de verdad sin que suene nada.
        byte[] mp3 = Mp3Silencio();
        string temporal = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "leonida_audio_bgm.mp3");
        HiloSta.Ejecutar(() =>
        {
            using var reproductor = new ReproductorMci();
            reproductor.Iniciar(mp3, ".mp3");
            Afirmar.Verdadero(reproductor.Reproduciendo, "debe quedar reproduciendo");
            reproductor.Iniciar(mp3, ".mp3");   // reiniciar no debe fallar ni dejar dos audios abiertos
            Afirmar.Verdadero(reproductor.Reproduciendo);
            reproductor.Detener();
            Afirmar.Falso(reproductor.Reproduciendo, "tras Detener ya no reproduce");
            Afirmar.Falso(System.IO.File.Exists(temporal), "Detener borra el archivo temporal");
        });
    }

    [Prueba]
    private static void Mci_PausarYReanudar_MantieneElRecursoAbierto()
    {
        byte[] mp3 = Mp3Silencio();
        HiloSta.Ejecutar(() =>
        {
            using var reproductor = new ReproductorMci();
            reproductor.Iniciar(mp3, ".mp3");
            reproductor.Pausar();
            Afirmar.Verdadero(reproductor.Pausado, "debe quedar pausado");
            Afirmar.Falso(reproductor.Reproduciendo, "no debe seguir reproduciendo");
            reproductor.Reanudar();
            Afirmar.Falso(reproductor.Pausado, "ya no debe quedar pausado");
            Afirmar.Verdadero(reproductor.Reproduciendo, "debe volver a reproducirse");
            reproductor.Detener();
        });
    }

    [Prueba]
    private static void Mci_DetenerSinHaberIniciado_NoHaceNada()
    {
        var reproductor = new ReproductorMci();
        reproductor.Detener();
        reproductor.Detener();
        Afirmar.Falso(reproductor.Reproduciendo);
    }
}
