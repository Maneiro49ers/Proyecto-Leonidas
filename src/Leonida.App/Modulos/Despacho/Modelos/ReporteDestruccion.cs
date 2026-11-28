using System.Text;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Utils;

namespace Leonida.App.Modulos.Despacho.Modelos;

/// <summary>Salida de la Fase 4: los paquetes señuelo destruidos, en el orden en que salieron de colaEliminados.</summary>
internal sealed class ReporteDestruccion
{
    public Registro[] Destruidos { get; }

    public int Cantidad => Destruidos.Length;

    public ReporteDestruccion(Registro[] destruidos)
    {
        Destruidos = destruidos;
    }

    public int[] Ids
    {
        get
        {
            var ids = new int[Destruidos.Length];
            for (int i = 0; i < Destruidos.Length; i++) ids[i] = Destruidos[i].Id;
            return ids;
        }
    }

    /// <summary>Una línea: cuántos se destruyeron y sus IDs.</summary>
    public string Resumen => Cantidad == 0
        ? "No había paquetes señuelo que destruir."
        : $"{Cantidad} paquetes señuelo destruidos. IDs: {string.Join(", ", Ids)}";

    /// <summary>
    /// Reporte completo: el resumen y, por cada señuelo, su ID, su canal y su texto descifrado
    /// (el payload de DESTRUIR llega invertido, igual que el de TEXTO). Líneas separadas por '\n'.
    /// </summary>
    public override string ToString()
    {
        if (Cantidad == 0) return Resumen;

        var reporte = new StringBuilder();
        reporte.Append("REPORTE DE DESTRUCCIÓN — ").Append(Resumen);
        for (int i = 0; i < Destruidos.Length; i++)
        {
            Registro r = Destruidos[i];
            reporte.Append('\n').Append($"• ({r.Id}) canal {r.Canal}: {Cifrado.Descifrar(r.Payload)}");
        }
        return reporte.ToString();
    }
}
