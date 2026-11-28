using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Despacho.Modelos;

namespace Leonida.App.Modulos.Despacho.Servicios;

/// <summary>
/// Fase 3 — <c>RoundRobinSimulator(canal1, canal2, canal3) → (colaGuardado, colaEliminados)</c>.
/// Despacha los 3 canales en turno estricto 1 → 2 → 3, un registro por canal por vuelta, hacia las
/// 2 máquinas compartidas, que son las colas <c>colaGuardado</c> y <c>colaEliminados</c>, y aplica los jammers INVERTIR.
/// </summary>
internal static class DespachadorRoundRobin
{
    public const string MaquinaGuardado = "colaGuardado";
    public const string MaquinaEliminados = "colaEliminados";

    /// <summary>
    /// Desencola los tres canales (quedan vacíos) y devuelve colaGuardado, colaEliminados y la bitácora.
    /// Un canal que se vacía antes que los demás pierde su turno; nunca se vacía un canal de corrido.
    /// </summary>
    public static ResultadoDespacho RoundRobinSimulator(ColaConBicola<Registro> canal1, ColaConBicola<Registro> canal2, ColaConBicola<Registro> canal3)
    {
        var resultado = new ResultadoDespacho();
        ColaConBicola<Registro>[] canales = { canal1, canal2, canal3 };

        while (!canal1.EstaVacia() || !canal2.EstaVacia() || !canal3.EstaVacia())
        {
            resultado.Vueltas++;
            for (int turno = 0; turno < canales.Length; turno++)
            {
                if (canales[turno].EstaVacia()) continue; // canal agotado: se salta al siguiente activo

                Registro registro = canales[turno].Desencolar()!;
                string destino = Enrutar(registro, resultado);
                resultado.Bitacora.Encolar(
                    $"Vuelta {resultado.Vueltas} · Canal {turno + 1} · ({registro.Id}) {registro.Operacion} → {destino}");
            }
        }
        return resultado;
    }

    /// <summary>Lleva el registro a su máquina según la operación y devuelve una descripción para la bitácora.</summary>
    private static string Enrutar(Registro registro, ResultadoDespacho resultado)
    {
        switch (registro.Operacion)
        {
            case Operaciones.Destruir:
                resultado.Eliminados.Encolar(registro);
                return "máquina " + MaquinaEliminados;

            case Operaciones.Invertir:
                int invertidos = InvertirLote(resultado.Guardado);
                resultado.Inversiones++;
                return $"JAMMER: invierte el lote de {invertidos} en {MaquinaGuardado} y se descarta";

            default: // AUDIO, IMAGEN, TEXTO
                resultado.Guardado.Encolar(registro);
                return "máquina " + MaquinaGuardado;
        }
    }

    /// <summary>
    /// Invierte la cola en el lugar: desencola todo a una <see cref="PilaConBicola{T}"/> auxiliar
    /// y lo re-encola desapilando. Devuelve cuántos elementos se invirtieron.
    /// </summary>
    internal static int InvertirLote(ColaConBicola<Registro> cola)
    {
        var pila = new PilaConBicola<Registro>();
        while (!cola.EstaVacia()) pila.Apilar(cola.Desencolar()!);

        int cantidad = pila.Cantidad;
        while (!pila.EstaVacia()) cola.Encolar(pila.Desapilar()!);
        return cantidad;
    }
}
