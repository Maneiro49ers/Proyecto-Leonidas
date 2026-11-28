using Leonida.App.Compartido.Estructuras;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Compartido.Estructuras;

internal static class PruebasColaConBicola
{
    [Prueba]
    private static void Nueva_EstaVacia()
    {
        var cola = new ColaConBicola<string>();
        Afirmar.Verdadero(cola.EstaVacia());
        Afirmar.Igual(0, cola.Cantidad);
        Afirmar.Nulo(cola.Desencolar(), "Desencolar");
        Afirmar.Nulo(cola.VerFrente(), "Frente");
        Afirmar.Nulo(cola.VerFinal(), "Fondo");
    }

    [Prueba]
    private static void Desencolar_SaleEnOrdenFifo()
    {
        var cola = new ColaConBicola<int>();
        cola.Encolar(1);
        cola.Encolar(2);
        cola.Encolar(3);
        Afirmar.Igual(3, cola.Cantidad);
        Afirmar.Igual(1, cola.Desencolar());
        Afirmar.Igual(2, cola.Desencolar());
        Afirmar.Igual(3, cola.Desencolar());
        Afirmar.Verdadero(cola.EstaVacia());
    }

    [Prueba]
    private static void FrenteYFondo_MiranSinQuitar()
    {
        var cola = new ColaConBicola<int>();
        cola.Encolar(10);
        cola.Encolar(20);
        cola.Encolar(30);
        Afirmar.Igual(10, cola.VerFrente());
        Afirmar.Igual(30, cola.VerFinal());
        Afirmar.Igual(3, cola.Cantidad);
        Afirmar.Secuencia(new[] { 10, 20, 30 }, cola.Recorrer());
    }

    [Prueba]
    private static void InvertirConPilaAuxiliar_DejaLaColaAlReves()
    {
        // Es el manejo del jammer INVERTIR de la Fase 3.
        var cola = new ColaConBicola<int>();
        for (int i = 1; i <= 4; i++) cola.Encolar(i);

        var pila = new PilaConBicola<int>();
        while (!cola.EstaVacia()) pila.Apilar(cola.Desencolar());
        while (!pila.EstaVacia()) cola.Encolar(pila.Desapilar());

        Afirmar.Secuencia(new[] { 4, 3, 2, 1 }, cola.Recorrer());
    }

    [Prueba]
    private static void InvertirColaVacia_NoHaceNada()
    {
        var cola = new ColaConBicola<int>();
        var pila = new PilaConBicola<int>();
        while (!cola.EstaVacia()) pila.Apilar(cola.Desencolar());
        while (!pila.EstaVacia()) cola.Encolar(pila.Desapilar());
        Afirmar.Verdadero(cola.EstaVacia());
    }
}
