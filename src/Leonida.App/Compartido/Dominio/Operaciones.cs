namespace Leonida.App.Compartido.Dominio;

/// <summary>Operaciones válidas de un <see cref="Registro"/>. Un solo lugar para no repetir cadenas.</summary>
public static class Operaciones
{
    public const string Audio = "AUDIO";
    public const string Imagen = "IMAGEN";
    public const string Texto = "TEXTO";
    public const string Destruir = "DESTRUIR";
    public const string Invertir = "INVERTIR";

    /// <summary><c>true</c> si la operación (ya en mayúsculas) es una de las cinco conocidas.</summary>
    public static bool EsValida(string operacion)
    {
        return operacion == Audio || operacion == Imagen || operacion == Texto
            || operacion == Destruir || operacion == Invertir;
    }
}
