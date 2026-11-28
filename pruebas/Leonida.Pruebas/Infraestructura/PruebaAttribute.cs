using System;

namespace Leonida.Pruebas.Infraestructura;

/// <summary>Marca un método estático sin parámetros como prueba. El corredor lo encuentra por reflexión.</summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class PruebaAttribute : Attribute
{
}
