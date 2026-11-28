using System.Globalization;
using System.Text;
using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Compartido.Utils;
using Leonida.App.Modulos.Recepcion.Modelos;

namespace Leonida.App.Modulos.Recepcion.Servicios;

/// <summary>
/// Fase 2 — <c>ChannelEnqueuer(contenido) → (canal1, canal2, canal3)</c>: extrae los campos de cada línea con una
/// <see cref="PilaConBicola{T}"/> de delimitadores y encola cada <see cref="Registro"/> en su canal.
/// </summary>
internal static class ClasificadorCanales
{
    /// <summary>
    /// Fase 2 — ChannelEnqueuer(contenido) → (canal1, canal2, canal3): recorre el contenido línea por línea,
    /// extrae cada Registro y lo encola en su canal.
    /// </summary>
    public static ResultadoClasificacion ChannelEnqueuer(string contenido)
    {
        return Clasificar(LectorArchivo.Lineas(contenido));
    }

    /// <summary>Clasifica todas las líneas sin consumir la cola de entrada.</summary>
    public static ResultadoClasificacion Clasificar(ColaConBicola<string> lineas)
    {
        var resultado = new ResultadoClasificacion();
        string[] todas = lineas.Recorrer();

        for (int i = 0; i < todas.Length; i++)
        {
            Registro? registro = Extraer(todas[i], out string? error);
            if (registro == null)
                resultado.Errores.Encolar($"Línea {i + 1}: {error} → {TextoVistaPrevia.Linea(todas[i])}");
            else
                resultado.Encolar(registro);
        }
        return resultado;
    }

    /// <summary>
    /// Recorre la línea carácter por carácter:
    /// <list type="number">
    /// <item>Fuera de un campo, un símbolo de apertura <c>( [ &lt; {</c> se apila y reinicia el <see cref="StringBuilder"/>.</item>
    /// <item>Mientras la pila no esté vacía, se acumulan los caracteres.</item>
    /// <item>El cierre correspondiente desapila; si la pila queda vacía, el texto acumulado se asigna al campo.</item>
    /// </list>
    /// Dentro de un campo solo cuentan su propia apertura y su propio cierre (anidados con la pila):
    /// así un TEXTO puede contener <c>(</c> o <c>:)</c> sin romper la extracción. El Payload <c>{}</c>
    /// va al final de la línea y lo cierra solo la última <c>}</c>, de modo que puede contener llaves.
    /// </summary>
    /// <returns>El registro, o <c>null</c> con el motivo en <paramref name="error"/>.</returns>
    public static Registro? Extraer(string linea, out string? error)
    {
        var pila = new PilaConBicola<char>();
        var acumulado = new StringBuilder();
        char apertura = '\0';
        string? id = null, canal = null, operacion = null, payload = null;

        for (int i = 0; i < linea.Length; i++)
        {
            char c = linea[i];

            if (pila.EstaVacia())
            {
                if (EsApertura(c))
                {
                    pila.Apilar(c);
                    apertura = c;
                    acumulado.Clear();
                }
                continue; // lo que está fuera de los delimitadores se ignora
            }

            if (c == apertura && apertura != '{')
            {
                pila.Apilar(c);          // apertura anidada del mismo tipo: es parte del contenido
                acumulado.Append(c);
            }
            else if (c == CierreDe(apertura))
            {
                // El Payload es el último campo y un TEXTO invertido puede traer llaves sueltas
                // («{ver nota}» llega como «}aton rev{»): solo lo cierra la última '}' de la línea.
                if (apertura == '{' && !SoloEspaciosDesde(linea, i + 1))
                {
                    acumulado.Append(c);
                    continue;
                }

                pila.Desapilar();
                if (!pila.EstaVacia())
                {
                    acumulado.Append(c); // cierra un anidado, sigue siendo contenido
                    continue;
                }

                string valor = acumulado.ToString();
                switch (apertura)
                {
                    case '(': if (id != null) { error = "campo () Id repetido"; return null; } id = valor; break;
                    case '[': if (canal != null) { error = "campo [] Canal repetido"; return null; } canal = valor; break;
                    case '<': if (operacion != null) { error = "campo <> Operación repetido"; return null; } operacion = valor; break;
                    default: if (payload != null) { error = "campo {} Payload repetido"; return null; } payload = valor; break;
                }
            }
            else
            {
                acumulado.Append(c);
            }
        }

        if (!pila.EstaVacia()) { error = $"falta cerrar '{apertura}'"; return null; }
        if (id == null) { error = "falta el campo () Id"; return null; }
        if (canal == null) { error = "falta el campo [] Canal"; return null; }
        if (operacion == null) { error = "falta el campo <> Operación"; return null; }
        if (payload == null) { error = "falta el campo {} Payload"; return null; }

        if (!int.TryParse(id.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int idNumero))
        { error = $"Id «{id}» no es un número"; return null; }

        if (!int.TryParse(canal.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int canalNumero)
            || canalNumero < 1 || canalNumero > 3)
        { error = $"Canal «{canal}» debe ser 1, 2 o 3"; return null; }

        string operacionNormalizada = operacion.Trim().ToUpperInvariant();
        if (!Operaciones.EsValida(operacionNormalizada))
        { error = $"Operación «{operacion}» desconocida"; return null; }

        error = null;
        return new Registro(idNumero, canalNumero, operacionNormalizada, payload.Trim());
    }

    private static bool SoloEspaciosDesde(string linea, int desde)
    {
        for (int i = desde; i < linea.Length; i++)
            if (!char.IsWhiteSpace(linea[i])) return false;
        return true;
    }

    private static bool EsApertura(char c)
    {
        return c == '(' || c == '[' || c == '<' || c == '{';
    }

    private static char CierreDe(char apertura)
    {
        switch (apertura)
        {
            case '(': return ')';
            case '[': return ']';
            case '<': return '>';
            default: return '}';
        }
    }
}
