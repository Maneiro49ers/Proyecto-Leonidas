using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Expediente.Modelos;

namespace Leonida.App.Modulos.Expediente.Servicios;

/// <summary>
/// Fase 6 — Carousel (spec §4.6): carrusel circular infinito sin listas ni índices.
/// La página visible es siempre el frente de la <see cref="Bicola{T}"/>; navegar es rotarla.
/// </summary>
internal sealed class Carrusel
{
    private readonly Bicola<Pagina> bicolaPaginas;

    public Carrusel(Bicola<Pagina> bicolaPaginas)
    {
        this.bicolaPaginas = bicolaPaginas;
    }

    /// <summary>Página visible: <c>bicolaPaginas.VerFrente()</c>, o <c>null</c> si no hay páginas.</summary>
    public Pagina? Actual => bicolaPaginas.VerFrente();

    public int Total => bicolaPaginas.Cantidad;

    /// <summary>«Siguiente &gt;» / flecha →: EliminarFrente → InsertarFinal.</summary>
    public Pagina? Siguiente()
    {
        if (bicolaPaginas.Cantidad > 1)
        {
            Pagina actual = bicolaPaginas.EliminarFrente()!;
            bicolaPaginas.InsertarFinal(actual);
        }
        return bicolaPaginas.VerFrente();
    }

    /// <summary>«&lt; Anterior» / flecha ←: EliminarFinal → InsertarFrente.</summary>
    public Pagina? Anterior()
    {
        if (bicolaPaginas.Cantidad > 1)
        {
            Pagina ultimo = bicolaPaginas.EliminarFinal()!;
            bicolaPaginas.InsertarFrente(ultimo);
        }
        return bicolaPaginas.VerFrente();
    }
}
