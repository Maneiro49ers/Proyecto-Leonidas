using System;
using System.Windows.Forms;
using Leonida.App.Aplicacion;

namespace Leonida.App;

internal static class Program
{
    /// <summary>Punto de entrada: abre el formulario principal, que arranca en la Portada.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormPrincipal());
    }
}
