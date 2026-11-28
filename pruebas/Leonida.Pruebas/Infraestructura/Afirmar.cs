using System;

namespace Leonida.Pruebas.Infraestructura;

/// <summary>Fallo de una afirmación dentro de una prueba.</summary>
internal sealed class FalloPrueba : Exception
{
    public FalloPrueba(string mensaje) : base(mensaje) { }
}

/// <summary>Afirmaciones mínimas (sin NuGet). Lanzan <see cref="FalloPrueba"/> si no se cumplen.</summary>
internal static class Afirmar
{
    public static void Verdadero(bool condicion, string mensaje = "se esperaba true")
    {
        if (!condicion) throw new FalloPrueba(mensaje);
    }

    public static void Falso(bool condicion, string mensaje = "se esperaba false")
    {
        if (condicion) throw new FalloPrueba(mensaje);
    }

    public static void Igual<T>(T esperado, T obtenido, string contexto = "")
    {
        if (!Equals(esperado, obtenido))
            throw new FalloPrueba($"{contexto} esperado: «{esperado}», obtenido: «{obtenido}»".Trim());
    }

    /// <summary>Compara dos arreglos elemento a elemento (mismo largo y mismo orden).</summary>
    public static void Secuencia<T>(T[] esperado, T[] obtenido, string contexto = "")
    {
        string texto = $"{contexto} esperado: [{string.Join(", ", esperado)}], obtenido: [{string.Join(", ", obtenido)}]".Trim();
        if (esperado.Length != obtenido.Length) throw new FalloPrueba(texto);
        for (int i = 0; i < esperado.Length; i++)
            if (!Equals(esperado[i], obtenido[i])) throw new FalloPrueba(texto);
    }

    public static void Nulo(object? valor, string contexto = "")
    {
        if (valor is not null) throw new FalloPrueba($"{contexto} se esperaba null, obtenido: «{valor}»".Trim());
    }

    /// <summary>Verifica que la acción lance una excepción del tipo indicado.</summary>
    public static void Lanza<TExcepcion>(Action accion) where TExcepcion : Exception
    {
        try { accion(); }
        catch (TExcepcion) { return; }
        catch (Exception e) { throw new FalloPrueba($"se esperaba {typeof(TExcepcion).Name}, se lanzó {e.GetType().Name}"); }
        throw new FalloPrueba($"se esperaba {typeof(TExcepcion).Name} y no se lanzó nada");
    }
}
