using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Despacho.Modelos;
using Leonida.App.Modulos.Despacho.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Modulos.Despacho;

internal static class PruebasDespacho
{
    // ── Ayudas ───────────────────────────────────────────────

    /// <summary>Cola de canal con registros «id:OPERACION», p. ej. Canal(1, "1:TEXTO", "4:DESTRUIR").</summary>
    private static ColaConBicola<Registro> Canal(int canal, params string[] registros)
    {
        var cola = new ColaConBicola<Registro>();
        foreach (string r in registros)
        {
            string[] partes = r.Split(':');
            cola.Encolar(new Registro(int.Parse(partes[0]), canal, partes[1], "x"));
        }
        return cola;
    }

    private static int[] Ids(ColaConBicola<Registro> cola)
    {
        Registro[] registros = cola.Recorrer();
        var ids = new int[registros.Length];
        for (int i = 0; i < registros.Length; i++) ids[i] = registros[i].Id;
        return ids;
    }

    // ── Round-Robin ──────────────────────────────────────────

    [Prueba]
    private static void Despachar_TurnoEstricto_UnRegistroPorCanalPorVuelta()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(
            Canal(1, "11:TEXTO", "12:TEXTO", "13:TEXTO"),
            Canal(2, "21:TEXTO", "22:TEXTO", "23:TEXTO"),
            Canal(3, "31:TEXTO", "32:TEXTO", "33:TEXTO"));

        Afirmar.Secuencia(new[] { 11, 21, 31, 12, 22, 32, 13, 23, 33 }, Ids(r.Guardado));
        Afirmar.Igual(3, r.Vueltas);
    }

    [Prueba]
    private static void Despachar_CanalQueSeVaciaAntes_PierdeSuTurnoSinFrenarALosDemas()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(
            Canal(1, "11:TEXTO"),
            Canal(2, "21:TEXTO", "22:TEXTO", "23:TEXTO"),
            Canal(3, "31:TEXTO", "32:TEXTO"));

        Afirmar.Secuencia(new[] { 11, 21, 31, 22, 32, 23 }, Ids(r.Guardado));
    }

    [Prueba]
    private static void Despachar_CanalVacioDesdeElInicio_SeSalta()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(
            Canal(1),
            Canal(2, "21:AUDIO", "22:IMAGEN"),
            Canal(3, "31:TEXTO"));

        Afirmar.Secuencia(new[] { 21, 31, 22 }, Ids(r.Guardado));
    }

    [Prueba]
    private static void Despachar_TresCanalesVacios_NoHaceNada()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(Canal(1), Canal(2), Canal(3));
        Afirmar.Verdadero(r.Guardado.EstaVacia());
        Afirmar.Verdadero(r.Eliminados.EstaVacia());
        Afirmar.Igual(0, r.Vueltas);
    }

    [Prueba]
    private static void Despachar_DejaLosCanalesVacios()
    {
        var c1 = Canal(1, "11:TEXTO");
        var c2 = Canal(2, "21:DESTRUIR");
        var c3 = Canal(3, "31:INVERTIR");
        DespachadorRoundRobin.RoundRobinSimulator(c1, c2, c3);
        Afirmar.Verdadero(c1.EstaVacia() && c2.EstaVacia() && c3.EstaVacia(), "los canales se consumen al despachar");
    }

    [Prueba]
    private static void Despachar_LasDosMaquinasSonColaGuardadoYColaEliminados()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(Canal(1, "11:TEXTO"), Canal(2, "21:DESTRUIR"), Canal(3, "31:INVERTIR"));
        string[] bitacora = r.Bitacora.Recorrer();
        Afirmar.Verdadero(bitacora[0].Contains("Canal 1 · (11) TEXTO → máquina colaGuardado"), bitacora[0]);
        Afirmar.Verdadero(bitacora[1].Contains("Canal 2 · (21) DESTRUIR → máquina colaEliminados"), bitacora[1]);
        Afirmar.Verdadero(bitacora[2].Contains("Canal 3 · (31) INVERTIR → JAMMER"), bitacora[2]);
        Afirmar.Falso(bitacora[0].Contains("Máquina 1") || bitacora[1].Contains("Máquina 2"), "ya no hay máquinas numeradas");
    }

    // ── Destinos por operación ───────────────────────────────

    [Prueba]
    private static void Despachar_DestruirVaAEliminadosYElRestoAGuardado()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(
            Canal(1, "1:AUDIO", "4:DESTRUIR"),
            Canal(2, "2:IMAGEN"),
            Canal(3, "3:TEXTO"));

        Afirmar.Secuencia(new[] { 1, 2, 3 }, Ids(r.Guardado));
        Afirmar.Secuencia(new[] { 4 }, Ids(r.Eliminados));
    }

    [Prueba]
    private static void Despachar_Invertir_InvierteElLoteAcumuladoYSeDescarta()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(
            Canal(1, "1:TEXTO", "4:TEXTO"),
            Canal(2, "2:TEXTO", "5:TEXTO"),
            Canal(3, "3:INVERTIR"));

        // Vuelta 1: 1, 2 → INVERTIR → [2, 1]. Vuelta 2: 4, 5 se agregan detrás.
        Afirmar.Secuencia(new[] { 2, 1, 4, 5 }, Ids(r.Guardado));
        Afirmar.Igual(1, r.Inversiones);
        Afirmar.Verdadero(r.Eliminados.EstaVacia(), "INVERTIR no va a eliminados");
    }

    [Prueba]
    private static void Despachar_InvertirConGuardadoVacio_NoRompeNada()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(Canal(1, "1:INVERTIR", "2:TEXTO"), Canal(2), Canal(3));
        Afirmar.Secuencia(new[] { 2 }, Ids(r.Guardado));
        Afirmar.Igual(1, r.Inversiones);
    }

    [Prueba]
    private static void Despachar_DosInvertir_DejanElLoteComoEstaba()
    {
        var r = DespachadorRoundRobin.RoundRobinSimulator(Canal(1, "1:TEXTO", "2:TEXTO", "8:INVERTIR", "9:INVERTIR"), Canal(2), Canal(3));
        Afirmar.Secuencia(new[] { 1, 2 }, Ids(r.Guardado));
        Afirmar.Igual(2, r.Inversiones);
    }

    // ── Fase 4: destrucción ──────────────────────────────────

    [Prueba]
    private static void Destruir_VaciaLaColaYReportaLosIdsEnOrden()
    {
        var eliminados = Canal(1, "105:DESTRUIR", "109:DESTRUIR", "112:DESTRUIR");
        ReporteDestruccion reporte = Destructor.Destruir(eliminados);

        Afirmar.Verdadero(eliminados.EstaVacia(), "colaEliminados queda vacía");
        Afirmar.Igual(3, reporte.Cantidad);
        Afirmar.Secuencia(new[] { 105, 109, 112 }, reporte.Ids);
        Afirmar.Igual("3 paquetes señuelo destruidos. IDs: 105, 109, 112", reporte.Resumen);
    }

    [Prueba]
    private static void Destruir_ColaVacia_ReportaCero()
    {
        ReporteDestruccion reporte = Destructor.Destruir(new ColaConBicola<Registro>());
        Afirmar.Igual(0, reporte.Cantidad);
        Afirmar.Igual("No había paquetes señuelo que destruir.", reporte.Resumen);
        Afirmar.Igual("No había paquetes señuelo que destruir.", reporte.ToString());
    }

    [Prueba]
    private static void Destroyer_DevuelveElReporteConCadaSenueloDescifrado()
    {
        var eliminados = new ColaConBicola<Registro>();
        eliminados.Encolar(new Registro(132, 1, Operaciones.Destruir, "71 aslaf anigáP"));
        eliminados.Encolar(new Registro(139, 3, Operaciones.Destruir, "81 aslaf anigáP"));

        string reporte = Destructor.Destroyer(eliminados);
        string[] lineas = reporte.Split((char)10);

        Afirmar.Verdadero(eliminados.EstaVacia(), "colaEliminados queda vacía");
        Afirmar.Igual(3, lineas.Length, "resumen + una línea por señuelo:");
        Afirmar.Igual("REPORTE DE DESTRUCCIÓN — 2 paquetes señuelo destruidos. IDs: 132, 139", lineas[0]);
        Afirmar.Igual("• (132) canal 1: Página falsa 17", lineas[1]);
        Afirmar.Igual("• (139) canal 3: Página falsa 18", lineas[2]);
    }
}
