using System.Text;
using Leonida.App.Compartido.Estructuras;

namespace Leonida.App.Compartido.Utils;

/// <summary>
/// Los payload de TEXTO y DESTRUIR llegan con sus caracteres invertidos. Lo usan la Fase 5 (páginas)
/// y la Fase 4 (reporte de los señuelos destruidos).
/// </summary>
public static class Cifrado
{
    /// <summary>Descifra un texto invertido: apila cada carácter en una pila y los desapila a un <see cref="StringBuilder"/>.</summary>
    public static string Descifrar(string cifrado)
    {
        var pila = new PilaConBicola<char>();
        for (int i = 0; i < cifrado.Length; i++) pila.Apilar(cifrado[i]);

        var texto = new StringBuilder(cifrado.Length);
        while (!pila.EstaVacia()) texto.Append(pila.Desapilar());
        return texto.ToString();
    }
}
