using Leonida.App.Compartido.Estructuras;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Compartido.Estructuras;

internal static class PruebasNodo
{
    [Prueba]
    private static void Constructor_GuardaElDatoYNaceSinVecinos()
    {
        var nodo = new Nodo<string>("A");
        Afirmar.Igual("A", nodo.Dato);
        Afirmar.Nulo(nodo.Siguiente, "Siguiente");
        Afirmar.Nulo(nodo.Anterior, "Anterior");
    }

    [Prueba]
    private static void Limpiar_SueltaDatoYEnlaces()
    {
        var a = new Nodo<string>("A");
        var b = new Nodo<string>("B");
        a.Siguiente = b;
        b.Anterior = a;

        b.Limpiar();

        Afirmar.Nulo(b.Dato, "Dato");
        Afirmar.Nulo(b.Anterior, "Anterior");
        Afirmar.Nulo(b.Siguiente, "Siguiente");
    }
}
