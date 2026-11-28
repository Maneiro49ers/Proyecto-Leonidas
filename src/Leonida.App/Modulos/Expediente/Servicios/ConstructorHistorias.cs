using System;
using System.Drawing;
using System.IO;
using Leonida.App.Compartido.Utils;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Expediente.Modelos;

namespace Leonida.App.Modulos.Expediente.Servicios;

/// <summary>
/// Fase 5 — <c>StoryBuilder(colaGuardado) → (Bicola&lt;Pagina&gt;, audioBase64)</c>: recorre colaGuardado en un
/// único ciclo, manteniendo el estado vigente (imagen y audio), y arma las páginas del carrusel.
/// </summary>
internal static class ConstructorHistorias
{
    /// <summary>
    /// Consume colaGuardado (queda vacía):
    /// <list type="bullet">
    /// <item>AUDIO → actualiza <c>audioBase64</c>. No crea página.</item>
    /// <item>IMAGEN → decodifica y actualiza <c>imagenActual</c>. No crea página.</item>
    /// <item>TEXTO → descifra con una pila y crea una página con la imagen vigente.</item>
    /// </list>
    /// Una imagen que se reemplaza sin que ningún TEXTO la haya usado se libera con <c>Dispose</c>.
    /// </summary>
    public static ResultadoExpediente StoryBuilder(ColaConBicola<Registro> colaGuardado)
    {
        var resultado = new ResultadoExpediente();
        Image? imagenActual = null;
        bool imagenUsada = false;
        string audioBase64 = "";
        int numeroPagina = 1;

        while (!colaGuardado.EstaVacia())
        {
            Registro registro = colaGuardado.Desencolar()!;

            switch (registro.Operacion)
            {
                case Operaciones.Audio:
                    audioBase64 = registro.Payload;
                    break;

                case Operaciones.Imagen:
                    Image? decodificada = DecodificarImagen(registro.Payload, out string? error);
                    if (decodificada != null)
                    {
                        if (imagenActual != null && !imagenUsada) imagenActual.Dispose(); // ninguna página la usó
                        imagenActual = decodificada;
                        imagenUsada = false;
                    }
                    else
                        resultado.Advertencias.Encolar($"IMAGEN ({registro.Id}) descartada: {error}. Se conserva la imagen anterior.");
                    break;

                case Operaciones.Texto:
                    string textoDescifrado = Descifrar(registro.Payload);
                    var nuevaPag = new Pagina(numeroPagina++, imagenActual, textoDescifrado);
                    resultado.Paginas.InsertarFinal(nuevaPag);
                    if (imagenActual != null) imagenUsada = true;
                    break;

                default: // DESTRUIR / INVERTIR no deberían llegar aquí (la Fase 3 los separa)
                    resultado.Advertencias.Encolar($"{registro.Operacion} ({registro.Id}) ignorado en el expediente.");
                    break;
            }
        }

        if (imagenActual != null && !imagenUsada) imagenActual.Dispose(); // última imagen sin página
        resultado.AudioBase64 = audioBase64;
        return resultado;
    }

    /// <summary>Descifra un TEXTO invertido con <c>PilaConBicola&lt;char&gt;</c> + <c>StringBuilder</c> (ver <see cref="Cifrado"/>).</summary>
    public static string Descifrar(string cifrado)
    {
        return Cifrado.Descifrar(cifrado);
    }

    /// <summary>
    /// Base64 → Bitmap. Se copia a un <see cref="Bitmap"/> nuevo para poder cerrar el stream
    /// (una Image creada con FromStream necesita su stream abierto mientras viva).
    /// </summary>
    /// <returns>La imagen, o <c>null</c> con el motivo en <paramref name="error"/>.</returns>
    public static Image? DecodificarImagen(string base64, out string? error)
    {
        try
        {
            byte[] imageBytes = Convert.FromBase64String(base64);
            using var ms = new MemoryStream(imageBytes);
            using Image original = Image.FromStream(ms);
            error = null;
            return new Bitmap(original);
        }
        catch (FormatException)
        {
            error = "el payload no es Base64 válido";
        }
        catch (ArgumentException)
        {
            error = "los datos no son una imagen reconocible";
        }
        return null;
    }
}
