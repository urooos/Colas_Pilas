using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas
{
    internal class Cola<T>
    {
        private T[] items;
    private int frente;     // Índice del elemento al frente
    private int final;      // Índice del último elemento agregado
    private int tamano;     // Cantidad de elementos actuales
    private int capacidad;

    public Cola(int capacidad = 10)
    {
        if (capacidad <= 0)
            throw new ArgumentException("La capacidad debe ser mayor que cero.");

        this.capacidad = capacidad;
        items = new T[capacidad];
        frente = 0;
        final = -1;
        tamano = 0;
    }

    /// <summary>
    /// Agrega un elemento al final de la cola.
    /// </summary>
    public void Enqueue(T elemento)
    {
        if (tamano == capacidad)
            throw new InvalidOperationException("La cola está llena.");

        final++;
        items[final] = elemento;
        tamano++;
    }

    /// <summary>
    /// Elimina y devuelve el elemento del frente de la cola.
    /// </summary>
    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("La cola está vacía.");

        T elemento = items[frente];
        items[frente] = default(T); // Opcional: limpiar referencia
        frente++;
        tamano--;
        return elemento;
    }

    /// <summary>
    /// Devuelve el elemento del frente sin eliminarlo.
    /// </summary>
    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("La cola está vacía.");

        return items[frente];
    }

    /// <summary>
    /// Indica si la cola está vacía.
    /// </summary>
    public bool IsEmpty()
    {
        return tamano == 0;
    }

    /// <summary>
    /// Devuelve una representación en string de la cola (frente -> final).
    /// </summary>
    public override string ToString()
    {
        if (IsEmpty())
            return "Cola: Vacio";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("Cola:");

        for (int i = frente; i <= final; i++)
        {
            sb.Append(items[i]);
            if (i < final)
                sb.Append(", ");
        }

        return sb.ToString();
    }
    }
}
