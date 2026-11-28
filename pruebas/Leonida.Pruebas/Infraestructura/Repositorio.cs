using System;
using System.IO;

namespace Leonida.Pruebas.Infraestructura;

/// <summary>Rutas del repo para las pruebas que usan archivos reales (p. ej. datos/transmisiones-ejemplo.txt).</summary>
internal static class Repositorio
{
    /// <summary>
    /// Carpeta que contiene Leonida.slnx, buscándola hacia arriba desde el ejecutable de pruebas y,
    /// si no está ahí (p. ej. compilado en otra carpeta), desde el directorio actual.
    /// </summary>
    public static string Raiz()
    {
        string? raiz = BuscarHaciaArriba(AppContext.BaseDirectory) ?? BuscarHaciaArriba(Environment.CurrentDirectory);
        if (raiz == null) throw new FalloPrueba("no se encontró la raíz del repo (Leonida.slnx)");
        return raiz;
    }

    private static string? BuscarHaciaArriba(string inicio)
    {
        DirectoryInfo? carpeta = new DirectoryInfo(inicio);
        while (carpeta != null && !File.Exists(Path.Combine(carpeta.FullName, "Leonida.slnx")))
            carpeta = carpeta.Parent;
        return carpeta?.FullName;
    }

    public static string ArchivoEjemplo() => Path.Combine(Raiz(), "datos", "transmisiones-ejemplo.txt");

    /// <summary>El transmisiones.txt oficial si está en datos/; si no, el de ejemplo.</summary>
    public static string ArchivoParaCapturas()
    {
        string oficial = Path.Combine(Raiz(), "datos", "transmisiones.txt");
        return File.Exists(oficial) ? oficial : ArchivoEjemplo();
    }
}
