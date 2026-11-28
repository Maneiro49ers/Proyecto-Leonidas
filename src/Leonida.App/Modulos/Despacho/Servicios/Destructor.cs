using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Despacho.Modelos;

namespace Leonida.App.Modulos.Despacho.Servicios;

/// <summary>
/// Fase 4 — <c>Destroyer(colaEliminados) → string</c>: vacía colaEliminados por desencolados sucesivos y
/// genera el reporte de los registros descartados. No pregunta nada: la confirmación Sí/No es responsabilidad
/// de la pantalla, antes de llamarlo.
/// </summary>
internal static class Destructor
{
    /// <summary>Vacía colaEliminados y devuelve el reporte de los registros descartados.</summary>
    public static string Destroyer(ColaConBicola<Registro> colaEliminados)
    {
        return Destruir(colaEliminados).ToString();
    }

    /// <summary>Igual que <see cref="Destroyer"/>, pero devuelve el reporte como objeto (IDs, cantidad, registros).</summary>
    public static ReporteDestruccion Destruir(ColaConBicola<Registro> colaEliminados)
    {
        var destruidos = new Registro[colaEliminados.Cantidad];
        int i = 0;
        while (!colaEliminados.EstaVacia())
            destruidos[i++] = colaEliminados.Desencolar()!;
        return new ReporteDestruccion(destruidos);
    }
}
