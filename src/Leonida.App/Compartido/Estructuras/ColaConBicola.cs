namespace Leonida.App.Compartido.Estructuras;

/// <summary>
/// Cola FIFO (primero en entrar, primero en salir) por <b>composición</b> sobre una
/// <see cref="Bicola{T}"/> privada: entra por el final y sale por el frente.
/// Se usa para los canales 1–3 (Fase 2) y para colaGuardado / colaEliminados (Fases 3–5).
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public class ColaConBicola<T>
{
    private readonly Bicola<T> bicola;

    /// <summary>Crea una cola vacía.</summary>
    public ColaConBicola()
    {
        bicola = new Bicola<T>();
    }

    /// <summary>Cantidad de elementos.</summary>
    public int Cantidad => bicola.Cantidad;

    /// <summary>Agrega un elemento al fondo.</summary>
    public void Encolar(T valor)
    {
        bicola.InsertarFinal(valor);
    }

    /// <summary>Quita y devuelve el primero, o <c>default(T)</c> si la cola está vacía.</summary>
    public T? Desencolar()
    {
        return bicola.EliminarFrente();
    }

    /// <summary>Devuelve el primero sin quitarlo, o <c>default(T)</c> si la cola está vacía.</summary>
    public T? VerFrente()
    {
        return bicola.VerFrente();
    }

    /// <summary>Devuelve el último sin quitarlo, o <c>default(T)</c> si la cola está vacía (extra, no obligatorio).</summary>
    public T? VerFinal()
    {
        return bicola.VerFinal();
    }

    /// <summary><c>true</c> si no hay elementos.</summary>
    public bool EstaVacia()
    {
        return bicola.EstaVacia();
    }

    /// <summary>Recorrido no destructivo: copia los elementos, del primero al último, sin alterar la cola.</summary>
    public T[] Recorrer()
    {
        return bicola.Recorrer();
    }
}
