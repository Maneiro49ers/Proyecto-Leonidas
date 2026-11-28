using Leonida.App.Compartido.Dominio;
using Leonida.App.Compartido.Estructuras;
using Leonida.App.Modulos.Recepcion.Modelos;
using Leonida.App.Modulos.Recepcion.Servicios;
using Leonida.Pruebas.Infraestructura;

namespace Leonida.Pruebas.Modulos.Recepcion;

internal static class PruebasClasificadorCanales
{
    private static Registro Valido(string linea)
    {
        Registro? registro = ClasificadorCanales.Extraer(linea, out string? error);
        if (registro == null) throw new FalloPrueba($"se esperaba un registro válido, error: {error}");
        Afirmar.Nulo(error, "error");
        return registro;
    }

    private static void Invalido(string linea, string fragmentoDelError)
    {
        Registro? registro = ClasificadorCanales.Extraer(linea, out string? error);
        Afirmar.Nulo(registro, $"«{linea}» debía rechazarse;");
        Afirmar.Verdadero(error != null && error.Contains(fragmentoDelError),
            $"el error «{error}» debía mencionar «{fragmentoDelError}»");
    }

    // ── Extracción correcta ──────────────────────────────────

    [Prueba]
    private static void Extraer_LineaCompleta_AsignaLosCuatroCampos()
    {
        Registro r = Valido("(101)[1]<IMAGEN>{iVBORw0KGgo=}");
        Afirmar.Igual(101, r.Id);
        Afirmar.Igual(1, r.Canal);
        Afirmar.Igual(Operaciones.Imagen, r.Operacion);
        Afirmar.Igual("iVBORw0KGgo=", r.Payload);
    }

    [Prueba]
    private static void Extraer_NormalizaEspaciosYMayusculas()
    {
        Registro r = Valido("  ( 7 ) [ 3 ] < texto > { aloh }  ");
        Afirmar.Igual(7, r.Id);
        Afirmar.Igual(3, r.Canal);
        Afirmar.Igual(Operaciones.Texto, r.Operacion);
        Afirmar.Igual("aloh", r.Payload);
    }

    [Prueba]
    private static void Extraer_PayloadVacio_EsValido()
    {
        Registro r = Valido("(9)[3]<INVERTIR>{}");
        Afirmar.Igual("", r.Payload);
    }

    [Prueba]
    private static void Extraer_TextoConParentesisYCorchetes_NoRompeElPayload()
    {
        Registro r = Valido("(5)[2]<TEXTO>{): esratluco )3 y 2 ,1( [x] <y>}");
        Afirmar.Igual("): esratluco )3 y 2 ,1( [x] <y>", r.Payload);
    }

    [Prueba]
    private static void Extraer_TextoConLlavesSueltasOInvertidas_SoloCierraLaUltimaLlave()
    {
        Afirmar.Igual(".}aton rev{ odibicer", Valido("(110)[1]<TEXTO>{.}aton rev{ odibicer}").Payload);
        Afirmar.Igual("a{b}c", Valido("(1)[1]<TEXTO>{a{b}c}").Payload);
    }

    [Prueba]
    private static void Extraer_CamposEnOtroOrden_TambienFunciona()
    {
        Registro r = Valido("[2](8)<AUDIO>{UklGR}");
        Afirmar.Igual(8, r.Id);
        Afirmar.Igual(2, r.Canal);
    }

    // ── Líneas inválidas ─────────────────────────────────────

    [Prueba]
    private static void Extraer_FaltaUnCampo_LoRechaza()
    {
        Invalido("(1)<TEXTO>{abc}", "[] Canal");
        Invalido("[1]<TEXTO>{abc}", "() Id");
        Invalido("(1)[1]{abc}", "<> Operación");
        Invalido("(1)[1]<TEXTO>", "{} Payload");
    }

    [Prueba]
    private static void Extraer_DelimitadorSinCerrar_LoRechaza()
    {
        Invalido("(1)[1]<TEXTO>{abc", "falta cerrar '{'");
        Invalido("(1)[1<TEXTO>{abc}", "falta cerrar '['");
    }

    [Prueba]
    private static void Extraer_ValoresFueraDeRango_LosRechaza()
    {
        Invalido("(uno)[1]<TEXTO>{a}", "Id");
        Invalido("(1)[4]<TEXTO>{a}", "Canal");
        Invalido("(1)[0]<TEXTO>{a}", "Canal");
        Invalido("(1)[1]<VIDEO>{a}", "VIDEO");
    }

    [Prueba]
    private static void Extraer_CampoRepetido_LoRechaza()
    {
        Invalido("(1)(2)[1]<TEXTO>{a}", "repetido");
    }

    // ── Clasificación por canales ────────────────────────────

    [Prueba]
    private static void Clasificar_EncolaCadaRegistroEnSuCanalRespetandoElOrden()
    {
        var lineas = new ColaConBicola<string>();
        lineas.Encolar("(1)[1]<TEXTO>{a}");
        lineas.Encolar("(2)[2]<TEXTO>{b}");
        lineas.Encolar("(3)[1]<DESTRUIR>{c}");
        lineas.Encolar("(4)[3]<INVERTIR>{}");
        lineas.Encolar("basura sin formato");
        lineas.Encolar("(5)[1]<AUDIO>{d}");

        ResultadoClasificacion r = ClasificadorCanales.Clasificar(lineas);

        Afirmar.Secuencia(new[] { 1, 3, 5 }, Ids(r.Canal1), "canal 1:");
        Afirmar.Secuencia(new[] { 2 }, Ids(r.Canal2), "canal 2:");
        Afirmar.Secuencia(new[] { 4 }, Ids(r.Canal3), "canal 3:");
        Afirmar.Igual(5, r.TotalRegistros);
        Afirmar.Igual(1, r.Errores.Cantidad);
        Afirmar.Verdadero(r.Errores.VerFrente()!.StartsWith("Línea 5:"), "el error indica el número de línea");
        Afirmar.Igual(6, lineas.Cantidad, "clasificar no consume las líneas leídas:");
    }

    private static int[] Ids(ColaConBicola<Registro> cola)
    {
        Registro[] registros = cola.Recorrer();
        var ids = new int[registros.Length];
        for (int i = 0; i < registros.Length; i++) ids[i] = registros[i].Id;
        return ids;
    }
}
