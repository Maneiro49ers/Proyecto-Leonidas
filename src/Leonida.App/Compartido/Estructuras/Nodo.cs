namespace Leonida.App.Compartido.Estructuras;

/// <summary>
/// Unidad básica de almacenamiento dinámico doblemente enlazado (spec §3.1).
/// Cada nodo vive en el heap y conoce a su vecino anterior y siguiente.
/// </summary>
/// <typeparam name="T">Tipo del dato almacenado.</typeparam>
public class Nodo<T>
{
    /// <summary>Elemento almacenado en el nodo.</summary>
    public T Dato;

    /// <summary>Nodo posterior, o <c>null</c> si este es el último.</summary>
    public Nodo<T>? Siguiente;

    /// <summary>Nodo previo, o <c>null</c> si este es el primero.</summary>
    public Nodo<T>? Anterior;

    /// <summary>Crea un nodo suelto (sin vecinos) con el valor dado.</summary>
    public Nodo(T valor)
    {
        Dato = valor;
        Siguiente = null;
        Anterior = null;
    }

    /// <summary>
    /// Desvincula el nodo: suelta sus referencias para que el recolector de basura
    /// pueda liberar tanto el nodo como el dato si nadie más los usa.
    /// </summary>
    public void Limpiar()
    {
        Dato = default!;
        Siguiente = null;
        Anterior = null;
    }
}
