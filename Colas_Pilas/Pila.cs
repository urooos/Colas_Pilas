using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas
{
    internal class Pila<T>
    {
        private T[] items;
        private int tope;       // Índice del elemento en la cima (tope) de la pila
        private int tamano;     // Cantidad de elementos actuales
        private int capacidad;

        public Pila(int capacidad = 10)
        {
            if (capacidad <= 0)
                throw new ArgumentException("La capacidad debe ser mayor que cero.");

            this.capacidad = capacidad;
            items = new T[capacidad];
            tope = -1;          // Pila vacía: tope = -1
            tamano = 0;
        }

        /// <summary>
        /// Agrega un elemento a la cima de la pila.
        /// </summary>
        public void Push(T elemento)
        {
            if (tamano == capacidad)
                throw new InvalidOperationException("La pila está llena.");

            tope++;
            items[tope] = elemento;
            tamano++;
        }

        /// <summary>
        /// Elimina y devuelve el elemento de la cima de la pila.
        /// </summary>
        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La pila está vacía.");

            T elemento = items[tope];
            items[tope] = default(T); // Opcional: limpiar referencia
            tope--;
            tamano--;
            return elemento;
        }

        /// <summary>
        /// Devuelve el elemento de la cima sin eliminarlo.
        /// </summary>
        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("La pila está vacía.");

            return items[tope];
        }

        /// <summary>
        /// Indica si la pila está vacía.
        /// </summary>
        public bool IsEmpty()
        {
            return tamano == 0;
        }

        /// <summary>
        /// Devuelve una representación en string de la pila (de abajo hacia arriba, cima al final).
        /// </summary>
        public override string ToString()
        {
            if (IsEmpty())
                return "Pila: Vacio";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Pila: ");

            for (int i = 0; i <= tope; i++)
            {
                sb.Append(items[i]);
                if (i < tope)
                    sb.Append(", ");
            }

            return sb.ToString();
        }
    }
}
