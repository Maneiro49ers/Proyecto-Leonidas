using Leonida.App.Compartido.Audio;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Despacho.Modelos;
using Leonida.App.Modulos.Despacho.Servicios;
using Leonida.App.Modulos.Expediente.Modelos;
using Leonida.App.Modulos.Expediente.Servicios;
using Leonida.App.Modulos.Recepcion.Modelos;
using Leonida.App.Modulos.Recepcion.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Integracion;

/// <summary>
/// Fases encadenadas sobre datos/transmisiones-ejemplo.txt, como lo hace el shell.
/// Vive fuera de Modulos/ porque cruza módulos (la regla de islas aplica a cada módulo, no a esto).
/// </summary>
internal static class PruebasFlujoCompleto
{
    private static int[] Ids(ColaConBicola<Registro> cola)
    {
        Registro[] registros = cola.Recorrer();
        var ids = new int[registros.Length];
        for (int i = 0; i < registros.Length; i++) ids[i] = registros[i].Id;
        return ids;
    }

    [Prueba]
    private static void Fases1a4_ConElArchivoDeEjemplo()
    {
        // Fases 1–2
        ResultadoClasificacion clasificacion = ClasificadorCanales.ChannelEnqueuer(LectorArchivo.FileReader(Repositorio.ArchivoEjemplo()));
        Afirmar.Igual(0, clasificacion.Errores.Cantidad);

        // Fase 3: el jammer (106) invierte el primer lote [101,102,103,104] y deja las páginas en orden.
        ResultadoDespacho despacho = DespachadorRoundRobin.RoundRobinSimulator(clasificacion.Canal1, clasificacion.Canal2, clasificacion.Canal3);
        Afirmar.Secuencia(new[] { 104, 103, 102, 101, 107, 108, 110, 111, 113 }, Ids(despacho.Guardado), "colaGuardado:");
        Afirmar.Secuencia(new[] { 105, 109, 112 }, Ids(despacho.Eliminados), "colaEliminados:");
        Afirmar.Igual(1, despacho.Inversiones);
        Afirmar.Igual(5, despacho.Vueltas);

        // Fase 4
        ReporteDestruccion reporte = Destructor.Destruir(despacho.Eliminados);
        Afirmar.Secuencia(new[] { 105, 109, 112 }, reporte.Ids);
        Afirmar.Igual(9, despacho.Guardado.Cantidad, "destruir no toca colaGuardado:");
    }

    [Prueba]
    private static void Fases1a6_ElExpedienteDeEjemploQuedaEnOrdenYConSusImagenes()
    {
        ResultadoClasificacion clasificacion = ClasificadorCanales.ChannelEnqueuer(LectorArchivo.FileReader(Repositorio.ArchivoEjemplo()));
        ResultadoDespacho despacho = DespachadorRoundRobin.RoundRobinSimulator(clasificacion.Canal1, clasificacion.Canal2, clasificacion.Canal3);

        // Fase 5
        ResultadoExpediente expediente = ConstructorHistorias.StoryBuilder(despacho.Guardado);
        Afirmar.Verdadero(expediente.Advertencias.EstaVacia(), $"advertencias: {expediente.Advertencias.VerFrente()}");
        Pagina[] p = expediente.Paginas.Recorrer();
        Afirmar.Igual(5, p.Length);
        for (int i = 0; i < p.Length; i++)
        {
            Afirmar.Igual(i + 1, p[i].Numero);
            Afirmar.Verdadero(p[i].Descripcion.StartsWith($"Página {i + 1}:"), $"página {i + 1} descifrada: «{p[i].Descripcion}»");
            Afirmar.Verdadero(p[i].Imagen != null, $"página {i + 1} con imagen");
        }
        Afirmar.Verdadero(ReferenceEquals(p[0].Imagen, p[1].Imagen), "páginas 1 y 2 comparten IMG1");
        Afirmar.Verdadero(ReferenceEquals(p[2].Imagen, p[3].Imagen), "páginas 3 y 4 comparten IMG2");
        Afirmar.Falso(ReferenceEquals(p[1].Imagen, p[2].Imagen), "la página 3 ya tiene otra imagen");
        Afirmar.Falso(ReferenceEquals(p[3].Imagen, p[4].Imagen), "la página 5 ya tiene otra imagen");
        Afirmar.Verdadero(p[3].Descripcion.Contains("{ver nota}"), "las llaves del texto sobreviven al descifrado");

        // Fase 6: Windows (winmm) entiende el audio del expediente (sin reproducirlo) y el carrusel rota sin perder páginas.
        byte[] audio = ReproductorAudio.Decodificar(expediente.AudioBase64, out string extension);
        int duracion = HiloSta.Calcular(() => ReproductorMci.DuracionMs(audio, extension));
        Afirmar.Verdadero(duracion > 1000, $"el audio de ejemplo dura unos 2 s, dio {duracion} ms");
        var carrusel = new Carrusel(expediente.Paginas);
        Afirmar.Igual(5, carrusel.Anterior()!.Numero);
        Afirmar.Igual(1, carrusel.Siguiente()!.Numero);
    }
}
