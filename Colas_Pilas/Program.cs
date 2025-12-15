using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Pilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("COLA");
            Console.WriteLine("=======================================");
            Cola<int> cola = new Cola<int>(5);

            cola.Enqueue(10);
            cola.Enqueue(20);
            cola.Enqueue(30);

            Console.WriteLine(cola);
            Console.WriteLine("Frente: " + cola.Peek());

            cola.Dequeue();
            Console.WriteLine(cola);

            Console.WriteLine("\n\n=======================================");
            Console.WriteLine("PILA");
            Console.WriteLine("======================================="); 
            Pila<int> pila = new Pila<int>(5);

            pila.Push(10);
            pila.Push(20);
            pila.Push(30);

            Console.WriteLine(pila);            // Usa ToString()
            Console.WriteLine("Cima: " + pila.Peek());

            pila.Pop();
            Console.WriteLine(pila);
        }
    }
}
