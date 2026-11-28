namespace Leonida.App.Compartido.Estructuras;

/// <summary>
/// Bicola (cola de doble extremo) sobre una lista doblemente enlazada. Inserta y elimina por ambos
/// extremos en O(1); es la base de <see cref="PilaConBicola{T}"/> y <see cref="ColaConBicola{T}"/>,
/// y del carrusel circular de la Fase 6. Nombres de las operaciones: los de la página oficial del proyecto.
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public class Bicola<T>
{
    /// <summary>Primer nodo (cabeza). <c>null</c> si la bicola está vacía.</summary>
    private Nodo<T>? Frente;

    /// <summary>Último nodo (cola). <c>null</c> si la bicola está vacía.</summary>
    private Nodo<T>? Final;

    /// <summary>Cantidad exacta de elementos activos.</summary>
    private int Contador;

    /// <summary>Crea una bicola vacía.</summary>
    public Bicola()
    {
        Frente = null;
        Final = null;
        Contador = 0;
    }

    /// <summary>Cantidad de elementos.</summary>
    public int Cantidad => Contador;

    /// <summary><c>true</c> si no hay elementos.</summary>
    public bool EstaVacia()
    {
        return Contador == 0 || Frente == null;
    }

    /// <summary>Agrega un elemento en la cabeza.</summary>
    /// <returns>Siempre <c>true</c> (la memoria dinámica no tiene tope fijo).</returns>
    public bool InsertarFrente(T valor)
    {
        var nuevo = new Nodo<T>(valor);
        if (EstaVacia())
        {
            Frente = nuevo;
            Final = nuevo;
        }
        else
        {
            nuevo.Siguiente = Frente;
            Frente!.Anterior = nuevo;
            Frente = nuevo;
        }
        Contador++;
        return true;
    }

    /// <summary>Agrega un elemento al final.</summary>
    /// <returns>Siempre <c>true</c> (la memoria dinámica no tiene tope fijo).</returns>
    public bool InsertarFinal(T valor)
    {
        var nuevo = new Nodo<T>(valor);
        if (EstaVacia())
        {
            Frente = nuevo;
            Final = nuevo;
        }
        else
        {
            nuevo.Anterior = Final;
            Final!.Siguiente = nuevo;
            Final = nuevo;
        }
        Contador++;
        return true;
    }

    /// <summary>Elimina y devuelve el elemento de la cabeza.</summary>
    /// <returns>El elemento, o <c>default(T)</c> si la bicola está vacía.</returns>
    public T? EliminarFrente()
    {
        if (EstaVacia()) return default;

        Nodo<T> eliminado = Frente!;
        T dato = eliminado.Dato;

        Frente = eliminado.Siguiente;
        if (Frente == null)
            Final = null;          // era el único elemento
        else
            Frente.Anterior = null;

        eliminado.Limpiar();
        Contador--;
        return dato;
    }

    /// <summary>Elimina y devuelve el elemento del final.</summary>
    /// <returns>El elemento, o <c>default(T)</c> si la bicola está vacía.</returns>
    public T? EliminarFinal()
    {
        if (EstaVacia()) return default;

        Nodo<T> eliminado = Final!;
        T dato = eliminado.Dato;

        Final = eliminado.Anterior;
        if (Final == null)
            Frente = null;         // era el único elemento
        else
            Final.Siguiente = null;

        eliminado.Limpiar();
        Contador--;
        return dato;
    }

    /// <summary>Devuelve el elemento de la cabeza sin eliminarlo.</summary>
    /// <returns>El elemento, o <c>default(T)</c> si la bicola está vacía.</returns>
    public T? VerFrente()
    {
        return EstaVacia() ? default : Frente!.Dato;
    }

    /// <summary>Devuelve el elemento del final sin eliminarlo.</summary>
    /// <returns>El elemento, o <c>default(T)</c> si la bicola está vacía.</returns>
    public T? VerFinal()
    {
        return EstaVacia() ? default : Final!.Dato;
    }

    /// <summary>
    /// Recorrido no destructivo: copia los elementos, del frente al final, a un arreglo nuevo para
    /// mostrarlos en la GUI. Solo sigue los enlaces <c>Siguiente</c>: la bicola queda intacta.
    /// </summary>
    public T[] Recorrer()
    {
        var elementos = new T[Contador];
        Nodo<T>? actual = Frente;
        int i = 0;
        while (actual != null)
        {
            elementos[i++] = actual.Dato;
            actual = actual.Siguiente;
        }
        return elementos;
    }

    /// <summary>
    /// Recorrido no destructivo en sentido contrario: del final al frente, siguiendo los enlaces
    /// <c>Anterior</c>. La bicola queda intacta.
    /// </summary>
    public T[] RecorrerInverso()
    {
        var elementos = new T[Contador];
        Nodo<T>? actual = Final;
        int i = 0;
        while (actual != null)
        {
            elementos[i++] = actual.Dato;
            actual = actual.Anterior;
        }
        return elementos;
    }
}
