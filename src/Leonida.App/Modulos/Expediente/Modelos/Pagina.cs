using System.Drawing;

namespace Leonida.App.Modulos.Expediente.Modelos;

/// <summary>Diapositiva del carrusel confidencial (spec §3.6). Solo los registros TEXTO crean páginas.</summary>
public class Pagina
{
    /// <summary>Número secuencial de página (1, 2, 3...).</summary>
    public int Numero { get; }

    /// <summary>Imagen vigente cuando apareció el TEXTO (heredada de la última IMAGEN), o <c>null</c> si no había.</summary>
    public Image? Imagen { get; }

    /// <summary>Texto ya descifrado.</summary>
    public string Descripcion { get; }

    public Pagina(int numero, Image? imagen, string descripcion)
    {
        Numero = numero;
        Imagen = imagen;
        Descripcion = descripcion;
    }

    public override string ToString()
    {
        return $"Página {Numero}: {Descripcion}";
    }
}
