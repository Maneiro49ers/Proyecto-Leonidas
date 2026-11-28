using System;
using System.Reflection;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas;

/// <summary>
/// Corredor de pruebas sin NuGet: busca por reflexión los métodos con [Prueba] y los ejecuta.
/// Uso: dotnet run --project pruebas/Leonida.Pruebas [filtro]   (filtro = parte del nombre de clase o método)
/// Sale con código 1 si alguna prueba falla.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (args.Length > 0 && args[0] == "--capturas")
            return CapturaPantallas.Generar(args.Length > 1 ? args[1] : "capturas");

        string? filtro = args.Length > 0 ? args[0] : null;
        int pasaron = 0, fallaron = 0;

        // Arreglos (Type[], MethodInfo[]): nada de System.Collections.
        foreach (Type tipo in Assembly.GetExecutingAssembly().GetTypes())
        {
            foreach (MethodInfo metodo in tipo.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (metodo.GetCustomAttribute<PruebaAttribute>() is null) continue;
                string nombre = $"{tipo.Name}.{metodo.Name}";
                if (filtro is not null && !nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)) continue;

                try
                {
                    metodo.Invoke(null, null);
                    pasaron++;
                    Escribir(ConsoleColor.Green, "  ✓ ", nombre);
                }
                catch (TargetInvocationException e)
                {
                    fallaron++;
                    Exception causa = e.InnerException ?? e;
                    string detalle = causa is FalloPrueba ? causa.Message : $"{causa.GetType().Name}: {causa.Message}";
                    Escribir(ConsoleColor.Red, "  ✗ ", $"{nombre} — {detalle}");
                }
            }
        }

        Console.WriteLine();
        Escribir(fallaron == 0 ? ConsoleColor.Green : ConsoleColor.Red, "", $"{pasaron} pasaron, {fallaron} fallaron");
        return fallaron == 0 ? 0 : 1;
    }

    private static void Escribir(ConsoleColor color, string prefijo, string texto)
    {
        Console.ForegroundColor = color;
        Console.Write(prefijo);
        Console.ResetColor();
        Console.WriteLine(texto);
    }
}
