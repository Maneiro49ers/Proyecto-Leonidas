namespace Leonida.App.Compartido.Estructuras;

/// <summary>
/// Pila LIFO (último en entrar, primero en salir) por <b>composición</b> sobre una
/// <see cref="Bicola{T}"/> privada: solo se opera por el frente.
/// Se usa para emparejar delimitadores (Fase 2), invertir el lote ante INVERTIR (Fase 3)
/// y descifrar los TEXTO (Fase 5).
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public class PilaConBicola<T>
{
    private readonly Bicola<T> bicola;

    /// <summary>Crea una pila vacía.</summary>
    public PilaConBicola()
    {
        bicola = new Bicola<T>();
    }

    /// <summary>Cantidad de elementos.</summary>
    public int Cantidad => bicola.Cantidad;

    /// <summary>Coloca un elemento en la cima.</summary>
    public void Apilar(T valor)
    {
        bicola.InsertarFrente(valor);
    }

    /// <summary>Quita y devuelve la cima, o <c>default(T)</c> si la pila está vacía.</summary>
    public T? Desapilar()
    {
        return bicola.EliminarFrente();
    }

    /// <summary>Devuelve la cima sin quitarla, o <c>default(T)</c> si la pila está vacía.</summary>
    public T? VerTope()
    {
        return bicola.VerFrente();
    }

    /// <summary><c>true</c> si no hay elementos.</summary>
    public bool EstaVacia()
    {
        return bicola.EstaVacia();
    }

    /// <summary>Recorrido no destructivo: copia los elementos, de la cima al fondo, sin alterar la pila.</summary>
    public T[] Recorrer()
    {
        return bicola.Recorrer();
    }
}
