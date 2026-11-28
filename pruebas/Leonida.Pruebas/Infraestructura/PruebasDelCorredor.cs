namespace Leonida.Pruebas.Infraestructura;

/// <summary>Prueba de humo: confirma que el corredor y las afirmaciones funcionan.</summary>
internal static class PruebasDelCorredor
{
    [Prueba]
    private static void Igual_ConValoresIguales_NoFalla() => Afirmar.Igual(3, 1 + 2);

    [Prueba]
    private static void Igual_ConValoresDistintos_LanzaFallo() =>
        Afirmar.Lanza<FalloPrueba>(() => Afirmar.Igual(3, 4));

    [Prueba]
    private static void Portada_TieneIntegrantes() =>
        Afirmar.Verdadero(Leonida.App.Modulos.Portada.Modelos.DatosEquipo.Integrantes.Length > 0, "la portada debe listar al menos un integrante");
}
