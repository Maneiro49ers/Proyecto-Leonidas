using System;
using System.IO;
using System.Text;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Compartido.Utils;
using Leonida.App.Modulos.Recepcion.Modelos;
using Leonida.App.Modulos.Recepcion.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Modulos.Recepcion;

internal static class PruebasLectorArchivo
{
    [Prueba]
    private static void Leer_DevuelveLasLineasEnOrdenSinLasVacias()
    {
        string ruta = Path.GetTempFileName();
        try
        {
            File.WriteAllText(ruta, "(1)[1]<TEXTO>{a}\r\n\r\n   \n(2)[2]<TEXTO>{b}\n", new UTF8Encoding(false));
            ColaConBicola<string> lineas = LectorArchivo.Leer(ruta);
            Afirmar.Secuencia(new[] { "(1)[1]<TEXTO>{a}", "(2)[2]<TEXTO>{b}" }, lineas.Recorrer());
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Prueba]
    private static void FileReader_DevuelveElContenidoCompletoYChannelEnqueuerLoClasifica()
    {
        string ruta = Path.GetTempFileName();
        try
        {
            string texto = "(1)[1]<TEXTO>{a}\r\n\r\n(2)[2]<DESTRUIR>{b}\n(3)[3]<INVERTIR>{}";
            File.WriteAllText(ruta, texto, new UTF8Encoding(false));

            string contenido = LectorArchivo.FileReader(ruta);
            Afirmar.Igual(texto, contenido, "FileReader devuelve el archivo tal cual:");

            ResultadoClasificacion r = ClasificadorCanales.ChannelEnqueuer(contenido);
            Afirmar.Igual(3, r.TotalRegistros);
            Afirmar.Igual(1, r.Canal1.Cantidad);
            Afirmar.Igual(1, r.Canal2.Cantidad);
            Afirmar.Igual(1, r.Canal3.Cantidad);
            Afirmar.Igual(0, r.Errores.Cantidad);
        }
        finally
        {
            File.Delete(ruta);
        }
    }

    [Prueba]
    private static void Leer_ArchivoInexistente_LanzaExcepcionDeArchivo()
    {
        Afirmar.Lanza<FileNotFoundException>(() => LectorArchivo.Leer(Path.Combine(Path.GetTempPath(), "no-existe-leonida.txt")));
    }

    [Prueba]
    private static void VistaPrevia_LineaCorta_SeMuestraCompleta()
    {
        Afirmar.Igual("(4)[1]<DESTRUIR>{x}", TextoVistaPrevia.Linea("(4)[1]<DESTRUIR>{x}"));
    }

    [Prueba]
    private static void VistaPrevia_LineaLarga_SeTruncaConSuLongitud()
    {
        string linea = "(101)[1]<IMAGEN>{" + new string('A', 2_450_102) + "}";
        string vista = TextoVistaPrevia.Linea(linea);

        Afirmar.Verdadero(vista.StartsWith("(101)[1]<IMAGEN>{AAAA"), vista);
        Afirmar.Verdadero(vista.EndsWith("...} [Longitud: 2,450,120 chars]"), vista);
        Afirmar.Verdadero(vista.Length < 100, "la vista previa debe ser corta");
    }

    [Prueba]
    private static void ArchivoDeEjemplo_SeClasificaCompletoSinErrores()
    {
        string ruta = Path.Combine(RaizDelRepo(), "datos", "transmisiones-ejemplo.txt");
        ResultadoClasificacion r = ClasificadorCanales.ChannelEnqueuer(LectorArchivo.FileReader(ruta));

        Afirmar.Igual(0, r.Errores.Cantidad, $"errores: {r.Errores.VerFrente()}");
        Afirmar.Igual(13, r.TotalRegistros);
        Afirmar.Igual(5, r.Canal1.Cantidad, "canal 1:");
        Afirmar.Igual(4, r.Canal2.Cantidad, "canal 2:");
        Afirmar.Igual(4, r.Canal3.Cantidad, "canal 3:");
    }

    private static string RaizDelRepo() => Repositorio.Raiz();
}
