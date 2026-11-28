using Leonida.App.Compartido.Estructuras;

namespace Leonida.App.Modulos.Expediente.Modelos;

/// <summary>Salida de la Fase 5: las páginas del carrusel y el audio de fondo.</summary>
internal sealed class ResultadoExpediente
{
    /// <summary>Páginas en orden (frente = página 1). Es la estructura que rota el carrusel.</summary>
    public Bicola<Pagina> Paginas { get; } = new();

    /// <summary>Último payload AUDIO visto (Base64 de un WAV), o "" si no hubo.</summary>
    public string AudioBase64 { get; set; } = "";

    /// <summary>Registros que no se pudieron usar (p. ej. una IMAGEN con Base64 inválido).</summary>
    public ColaConBicola<string> Advertencias { get; } = new();
}
