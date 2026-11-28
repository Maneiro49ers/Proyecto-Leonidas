using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace Leonida.Pruebas.Infraestructura;

/// <summary>
/// Ejecuta una acción en un hilo STA, como el hilo de interfaz de la app. El corredor de pruebas corre en un hilo MTA,
/// y MCI (<c>winmm.dll</c>, tipo mpegvideo) solo carga su controlador de MP3 en un hilo STA.
/// </summary>
internal static class HiloSta
{
    /// <summary>Corre la acción en un hilo STA y espera a que termine; si falla, relanza la misma excepción.</summary>
    public static void Ejecutar(Action accion)
    {
        Exception? error = null;
        var hilo = new Thread(() =>
        {
            try
            {
                accion();
            }
            catch (Exception e)
            {
                error = e;
            }
        });
        hilo.SetApartmentState(ApartmentState.STA);
        hilo.Start();
        hilo.Join();
        if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
    }

    /// <summary>Igual que <see cref="Ejecutar"/> pero devuelve un valor.</summary>
    public static T Calcular<T>(Func<T> funcion)
    {
        T resultado = default!;
        Ejecutar(() => resultado = funcion());
        return resultado;
    }
}
