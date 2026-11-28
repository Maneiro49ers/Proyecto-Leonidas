using Leonida.App.Compartido.Estructuras;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Compartido.Estructuras;

internal static class PruebasBicola
{
    private static Bicola<int> Con(params int[] valores)
    {
        var bicola = new Bicola<int>();
        foreach (int v in valores) bicola.InsertarFinal(v);
        return bicola;
    }

    // ── Vacía ────────────────────────────────────────────────

    [Prueba]
    private static void Nueva_EstaVaciaConTamañoCero()
    {
        var bicola = new Bicola<int>();
        Afirmar.Verdadero(bicola.EstaVacia());
        Afirmar.Igual(0, bicola.Cantidad);
        Afirmar.Secuencia(new int[0], bicola.Recorrer());
    }

    [Prueba]
    private static void Vacia_ExtraerYVerDevuelvenDefaultSinRomperse()
    {
        var bicola = new Bicola<string>();
        Afirmar.Nulo(bicola.EliminarFrente(), "EliminarFrente");
        Afirmar.Nulo(bicola.EliminarFinal(), "EliminarFinal");
        Afirmar.Nulo(bicola.VerFrente(), "VerFrente");
        Afirmar.Nulo(bicola.VerFinal(), "VerFinal");
        Afirmar.Igual(0, bicola.Cantidad, "el contador no debe bajar de 0:");
    }

    // ── Inserción ────────────────────────────────────────────

    [Prueba]
    private static void InsertarFinal_ConservaOrdenDeLlegada()
    {
        var bicola = Con(1, 2, 3);
        Afirmar.Secuencia(new[] { 1, 2, 3 }, bicola.Recorrer());
        Afirmar.Igual(3, bicola.Cantidad);
        Afirmar.Igual(1, bicola.VerFrente());
        Afirmar.Igual(3, bicola.VerFinal());
    }

    [Prueba]
    private static void InsertarFrente_QuedaEnLaCabeza()
    {
        var bicola = new Bicola<int>();
        Afirmar.Verdadero(bicola.InsertarFrente(1));
        bicola.InsertarFrente(2);
        bicola.InsertarFrente(3);
        Afirmar.Secuencia(new[] { 3, 2, 1 }, bicola.Recorrer());
        Afirmar.Igual(3, bicola.VerFrente());
        Afirmar.Igual(1, bicola.VerFinal());
    }

    [Prueba]
    private static void Insertar_UnSoloElemento_FrenteYFinalSonElMismo()
    {
        var bicola = new Bicola<int>();
        bicola.InsertarFrente(7);
        Afirmar.Igual(7, bicola.VerFrente());
        Afirmar.Igual(7, bicola.VerFinal());
    }

    // ── Extracción ───────────────────────────────────────────

    [Prueba]
    private static void EliminarFrente_SacaEnOrdenFifo()
    {
        var bicola = Con(1, 2, 3);
        Afirmar.Igual(1, bicola.EliminarFrente());
        Afirmar.Igual(2, bicola.EliminarFrente());
        Afirmar.Igual(3, bicola.EliminarFrente());
        Afirmar.Verdadero(bicola.EstaVacia());
    }

    [Prueba]
    private static void EliminarFinal_SacaDesdeElFondo_RecorreLosEnlacesAnterior()
    {
        var bicola = Con(1, 2, 3);
        Afirmar.Igual(3, bicola.EliminarFinal());
        Afirmar.Igual(2, bicola.EliminarFinal());
        Afirmar.Igual(1, bicola.EliminarFinal());
        Afirmar.Verdadero(bicola.EstaVacia());
    }

    [Prueba]
    private static void ExtraerElUnico_DejaLaBicolaReutilizable()
    {
        var bicola = Con(5);
        Afirmar.Igual(5, bicola.EliminarFinal());
        Afirmar.Verdadero(bicola.EstaVacia());

        // Frente y Final deben haber quedado en null: insertar de nuevo funciona por ambos lados.
        bicola.InsertarFinal(8);
        bicola.InsertarFrente(6);
        Afirmar.Secuencia(new[] { 6, 8 }, bicola.Recorrer());
    }

    [Prueba]
    private static void ExtraccionesMezcladas_MantienenLosExtremosCoherentes()
    {
        var bicola = Con(1, 2, 3, 4);
        Afirmar.Igual(1, bicola.EliminarFrente());
        Afirmar.Igual(4, bicola.EliminarFinal());
        Afirmar.Secuencia(new[] { 2, 3 }, bicola.Recorrer());
        Afirmar.Igual(2, bicola.Cantidad);
        Afirmar.Igual(2, bicola.VerFrente());
        Afirmar.Igual(3, bicola.VerFinal());
    }

    // ── Consulta sin alterar ─────────────────────────────────

    [Prueba]
    private static void VerYRecorrer_NoAlteranLaEstructura()
    {
        var bicola = Con(1, 2, 3);
        bicola.VerFrente();
        bicola.VerFinal();
        var copia = bicola.Recorrer();
        copia[0] = 99; // modificar la copia no toca la bicola

        Afirmar.Igual(3, bicola.Cantidad);
        Afirmar.Secuencia(new[] { 1, 2, 3 }, bicola.Recorrer());
    }

    [Prueba]
    private static void RecorrerInverso_VaDelFinalAlFrenteSinAlterarLaBicola()
    {
        var bicola = Con(1, 2, 3);
        Afirmar.Secuencia(new[] { 3, 2, 1 }, bicola.RecorrerInverso());
        Afirmar.Secuencia(new[] { 1, 2, 3 }, bicola.Recorrer(), "el recorrido normal no cambia:");
        Afirmar.Igual(3, bicola.Cantidad);
        Afirmar.Secuencia(new int[0], new Bicola<int>().RecorrerInverso(), "vacía:");
    }

    [Prueba]
    private static void RecorrerInverso_TrasInsertarPorElFrente_ReflejaLosEnlacesAnterior()
    {
        var bicola = new Bicola<int>();
        bicola.InsertarFrente(1);
        bicola.InsertarFrente(2);
        bicola.InsertarFinal(3);
        Afirmar.Secuencia(new[] { 2, 1, 3 }, bicola.Recorrer());
        Afirmar.Secuencia(new[] { 3, 1, 2 }, bicola.RecorrerInverso());
    }

    // ── Uso del carrusel (Fase 6) ────────────────────────────

    [Prueba]
    private static void RotarAdelante_DaLaVueltaCompleta()
    {
        var bicola = Con(1, 2, 3);
        int[] vistos = new int[4];
        for (int i = 0; i < 4; i++)
        {
            vistos[i] = bicola.VerFrente();
            bicola.InsertarFinal(bicola.EliminarFrente());
        }
        Afirmar.Secuencia(new[] { 1, 2, 3, 1 }, vistos);
        Afirmar.Igual(3, bicola.Cantidad, "rotar no cambia la cantidad:");
    }

    [Prueba]
    private static void RotarAtras_VaAlUltimoYDeshaceRotarAdelante()
    {
        var bicola = Con(1, 2, 3);
        bicola.InsertarFrente(bicola.EliminarFinal());
        Afirmar.Igual(3, bicola.VerFrente(), "«Anterior» desde la página 1 lleva a la última:");

        bicola.InsertarFinal(bicola.EliminarFrente());
        Afirmar.Secuencia(new[] { 1, 2, 3 }, bicola.Recorrer());
    }

    // ── Volumen ──────────────────────────────────────────────

    [Prueba]
    private static void MuchosElementos_ContadorYOrdenCorrectos()
    {
        var bicola = new Bicola<int>();
        for (int i = 0; i < 100_000; i++) bicola.InsertarFinal(i);
        Afirmar.Igual(100_000, bicola.Cantidad);

        for (int i = 0; i < 100_000; i++)
            if (bicola.EliminarFrente() != i) throw new FalloPrueba($"orden roto en el elemento {i}");
        Afirmar.Verdadero(bicola.EstaVacia());
    }
}
