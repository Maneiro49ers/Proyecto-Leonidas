using System;
using System.IO;
using System.Text;
using Leonida.App.Compartido.Estructuras;

namespace Leonida.App.Modulos.Recepcion.Servicios;

/// <summary>Fase 1 — <c>FileReader(ruta) → string</c>: lee el archivo de transmisiones y lo prepara para la Fase 2.</summary>
internal static class LectorArchivo
{
    public const string NombreArchivo = "transmisiones.txt";

    /// <summary>
    /// Fase 1 — FileReader: lee el archivo completo y devuelve su contenido para pasarlo a la Fase 2
    /// (<c>File.ReadAllText</c>, como en la guía oficial). Detecta UTF-8 con o sin BOM.
    /// </summary>
    /// <exception cref="FileNotFoundException">Si el archivo no existe.</exception>
    public static string FileReader(string ruta)
    {
        return File.ReadAllText(ruta, Encoding.UTF8);
    }

    /// <summary>Separa el contenido en sus líneas no vacías, en orden (<c>StringReader</c>, línea por línea).</summary>
    public static ColaConBicola<string> Lineas(string contenido)
    {
        var lineas = new ColaConBicola<string>();
        using var lector = new StringReader(contenido);
        string? linea;
        while ((linea = lector.ReadLine()) != null)
        {
            if (linea.Trim().Length == 0) continue;
            lineas.Encolar(linea);
        }
        return lineas;
    }

    /// <summary>Atajo: <see cref="FileReader"/> + <see cref="Lineas"/>.</summary>
    public static ColaConBicola<string> Leer(string ruta)
    {
        return Lineas(FileReader(ruta));
    }

    /// <summary>
    /// Carpeta donde abrir el diálogo de carga: la primera <c>datos/</c> que aparezca subiendo desde la carpeta del
    /// ejecutable (<c>AppContext.BaseDirectory</c>) hacia la raíz del repo. <c>null</c> si no hay ninguna.
    /// </summary>
    public static string? CarpetaDatos()
    {
        DirectoryInfo? carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (carpeta != null)
        {
            string candidata = Path.Combine(carpeta.FullName, "datos");
            if (Directory.Exists(candidata)) return candidata;
            carpeta = carpeta.Parent;
        }
        return null;
    }
}
