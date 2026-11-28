using System;
using System.Diagnostics;
using System.IO;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Modulos.Despacho.Modelos;
using Leonida.App.Modulos.Despacho.Servicios;
using Leonida.App.Modulos.Expediente.Modelos;
using Leonida.App.Modulos.Expediente.Servicios;
using Leonida.App.Modulos.Recepcion.Modelos;
using Leonida.App.Modulos.Recepcion.Servicios;
using Leonida.App.Compartido.Audio;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Integracion;

/// <summary>
/// Las fases 1–5 sobre el <c>datos/transmisiones.txt</c> oficial (de https://diegotineo.github.io/P1D3/).
/// Sus textos vienen numerados del 1 al 19, así que sirven de prueba exacta: si el Round-Robin y los
/// cinco INVERTIR funcionan, las páginas deben salir en ese orden.
/// </summary>
internal static class PruebasArchivoOficial
{
    [Prueba]
    private static void ArchivoOficial_LasPaginasSalenEnOrdenDel1Al19()
    {
        string ruta = Path.Combine(Repositorio.Raiz(), "datos", "transmisiones.txt");
        Afirmar.Verdadero(File.Exists(ruta), "falta datos/transmisiones.txt (se descarga de la página oficial del proyecto)");

        var reloj = Stopwatch.StartNew();

        // Fases 1–2
        ResultadoClasificacion clasificacion = ClasificadorCanales.ChannelEnqueuer(LectorArchivo.FileReader(ruta));
        Afirmar.Igual(0, clasificacion.Errores.Cantidad, $"líneas descartadas: {clasificacion.Errores.VerFrente()}");
        Afirmar.Igual(49, clasificacion.TotalRegistros, "registros:");
        Afirmar.Igual(17, clasificacion.Canal1.Cantidad, "canal 1:");
        Afirmar.Igual(16, clasificacion.Canal2.Cantidad, "canal 2:");
        Afirmar.Igual(16, clasificacion.Canal3.Cantidad, "canal 3:");

        // Fase 3
        ResultadoDespacho despacho = DespachadorRoundRobin.RoundRobinSimulator(clasificacion.Canal1, clasificacion.Canal2, clasificacion.Canal3);
        Afirmar.Igual(5, despacho.Inversiones, "jammers INVERTIR:");
        Afirmar.Igual(5, despacho.Eliminados.Cantidad, "señuelos DESTRUIR:");
        Afirmar.Igual(39, despacho.Guardado.Cantidad, "19 IMAGEN + 19 TEXTO + 1 AUDIO:");

        // Fase 4
        string reporte = Destructor.Destroyer(despacho.Eliminados);
        Afirmar.Verdadero(despacho.Eliminados.EstaVacia(), "Destroyer vacía colaEliminados");
        Afirmar.Verdadero(reporte.StartsWith("REPORTE DE DESTRUCCIÓN — 5 paquetes señuelo destruidos."), reporte);
        Afirmar.Igual(6, reporte.Split((char)10).Length, "resumen + 5 señuelos:");
        Afirmar.Verdadero(reporte.Contains("17. Los archivos federales"), "el reporte muestra el texto descifrado de cada señuelo");

        // Fase 5
        ResultadoExpediente expediente = ConstructorHistorias.StoryBuilder(despacho.Guardado);
        reloj.Stop();
        Console.WriteLine($"    [oficial] fases 1–5 en {reloj.ElapsedMilliseconds} ms");

        Afirmar.Verdadero(expediente.Advertencias.EstaVacia(), $"advertencias: {expediente.Advertencias.VerFrente()}");
        Pagina[] paginas = expediente.Paginas.Recorrer();
        Afirmar.Igual(19, paginas.Length, "páginas:");
        for (int i = 0; i < paginas.Length; i++)
        {
            string esperado = $"{i + 1}. ";
            Afirmar.Verdadero(paginas[i].Descripcion.StartsWith(esperado),
                $"la página {i + 1} debe empezar con «{esperado}», empieza con «{Recortar(paginas[i].Descripcion)}»");
            Afirmar.Igual(i + 1, paginas[i].Numero, "número de página:");
            Afirmar.Verdadero(paginas[i].Imagen != null, $"la página {i + 1} tiene imagen");
        }
        Afirmar.Verdadero(reloj.ElapsedMilliseconds < 15000, $"las fases 1–5 tardaron demasiado: {reloj.ElapsedMilliseconds} ms");

        // Cada TEXTO llegó con su propia IMAGEN delante: ninguna imagen se repite entre páginas.
        for (int a = 0; a < paginas.Length; a++)
            for (int b = a + 1; b < paginas.Length; b++)
                Afirmar.Falso(ReferenceEquals(paginas[a].Imagen, paginas[b].Imagen), $"las páginas {a + 1} y {b + 1} comparten imagen");

        // Fase 6: el audio es un MP3 y Windows lo entiende (se abre y se mide, sin reproducirlo).
        byte[] audio = ReproductorAudio.Decodificar(expediente.AudioBase64, out string extension);
        Afirmar.Igual(".mp3", extension, "formato del audio:");
        int duracion = HiloSta.Calcular(() => ReproductorMci.DuracionMs(audio, extension));
        Afirmar.Verdadero(duracion > 30000, $"el MP3 debe durar más de 30 s, dura {duracion} ms");
        Console.WriteLine($"    [oficial] audio MP3 de {audio.Length / 1024} KB, {duracion / 1000.0:F1} s");
    }

    private static string Recortar(string texto)
    {
        return texto.Length <= 40 ? texto : texto.Substring(0, 40) + "…";
    }
}
