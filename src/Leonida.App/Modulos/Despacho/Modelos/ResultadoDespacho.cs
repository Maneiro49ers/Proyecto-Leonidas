using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;

namespace Leonida.App.Modulos.Despacho.Modelos;

/// <summary>
/// Salida de la Fase 3: las 2 máquinas compartidas (colaGuardado y colaEliminados) y la bitácora de turnos.
/// </summary>
internal sealed class ResultadoDespacho
{
    /// <summary>Máquina colaGuardado: AUDIO, IMAGEN y TEXTO en el orden final (ya aplicados los INVERTIR). Entrada de la Fase 5.</summary>
    public ColaConBicola<Registro> Guardado { get; } = new();

    /// <summary>Máquina colaEliminados: paquetes señuelo DESTRUIR, pendientes de confirmación (Fase 4).</summary>
    public ColaConBicola<Registro> Eliminados { get; } = new();

    /// <summary>Una línea por registro despachado: vuelta, canal, registro y máquina de destino.</summary>
    public ColaConBicola<string> Bitacora { get; } = new();

    /// <summary>Cuántos jammers INVERTIR se aplicaron.</summary>
    public int Inversiones { get; set; }

    /// <summary>Cuántas vueltas completas dio el Round-Robin.</summary>
    public int Vueltas { get; set; }
}
