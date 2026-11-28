using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;

namespace Leonida.App.Modulos.Recepcion.Modelos;

/// <summary>Salida de la Fase 2: las tres colas de canal y las líneas que no se pudieron interpretar.</summary>
internal sealed class ResultadoClasificacion
{
    public ColaConBicola<Registro> Canal1 { get; } = new();
    public ColaConBicola<Registro> Canal2 { get; } = new();
    public ColaConBicola<Registro> Canal3 { get; } = new();

    /// <summary>Descripción de cada línea descartada (número de línea, motivo y vista previa).</summary>
    public ColaConBicola<string> Errores { get; } = new();

    public int TotalRegistros => Canal1.Cantidad + Canal2.Cantidad + Canal3.Cantidad;

    /// <summary>Encola el registro en la cola de su canal. El canal ya viene validado (1–3).</summary>
    public void Encolar(Registro registro)
    {
        if (registro.Canal == 1) Canal1.Encolar(registro);
        else if (registro.Canal == 2) Canal2.Encolar(registro);
        else Canal3.Encolar(registro);
    }
}
