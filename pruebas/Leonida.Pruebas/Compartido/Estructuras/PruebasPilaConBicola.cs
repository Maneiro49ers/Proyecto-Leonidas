using System.Text;
using Leonida.App.Compartido.Estructuras;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Compartido.Estructuras;

internal static class PruebasPilaConBicola
{
    [Prueba]
    private static void Nueva_EstaVacia()
    {
        var pila = new PilaConBicola<int>();
        Afirmar.Verdadero(pila.EstaVacia());
        Afirmar.Igual(0, pila.Cantidad);
        Afirmar.Igual(0, pila.Desapilar(), "desapilar vacía devuelve default:");
        Afirmar.Igual(0, pila.VerTope(), "tope de vacía devuelve default:");
    }

    [Prueba]
    private static void Desapilar_SaleEnOrdenLifo()
    {
        var pila = new PilaConBicola<int>();
        pila.Apilar(1);
        pila.Apilar(2);
        pila.Apilar(3);
        Afirmar.Igual(3, pila.Cantidad);
        Afirmar.Igual(3, pila.Desapilar());
        Afirmar.Igual(2, pila.Desapilar());
        Afirmar.Igual(1, pila.Desapilar());
        Afirmar.Verdadero(pila.EstaVacia());
    }

    [Prueba]
    private static void Tope_MiraSinQuitar()
    {
        var pila = new PilaConBicola<string>();
        pila.Apilar("(");
        pila.Apilar("[");
        Afirmar.Igual("[", pila.VerTope());
        Afirmar.Igual(2, pila.Cantidad);
        Afirmar.Secuencia(new[] { "[", "(" }, pila.Recorrer(), "de la cima al fondo:");
    }

    [Prueba]
    private static void ApilarYDesapilarCaracteres_InvierteElTexto()
    {
        // Es el descifrado de los TEXTO de la Fase 5.
        var pila = new PilaConBicola<char>();
        foreach (char c in "odaterces") pila.Apilar(c);

        var texto = new StringBuilder();
        while (!pila.EstaVacia()) texto.Append(pila.Desapilar());

        Afirmar.Igual("secretado", texto.ToString());
    }
}
