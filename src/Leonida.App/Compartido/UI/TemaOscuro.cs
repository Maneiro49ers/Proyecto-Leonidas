using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Leonida.App.Compartido.UI;

/// <summary>
/// Pide a Windows que dibuje en oscuro las barras de desplazamiento de un control (tema «DarkMode_Explorer»,
/// Windows 10 1809 o superior). Si el sistema no lo soporta, la llamada falla en silencio y quedan las barras normales.
/// </summary>
internal static class TemaOscuro
{
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string? subIdList);

    /// <summary>Aplica el tema oscuro al control. Llamar cuando ya tiene su handle (p. ej. desde OnHandleCreated).</summary>
    public static void Aplicar(Control control)
    {
        if (!control.IsHandleCreated) return;
        try
        {
            SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        }
        catch (DllNotFoundException)
        {
        }
        catch (EntryPointNotFoundException)
        {
        }
    }
}
