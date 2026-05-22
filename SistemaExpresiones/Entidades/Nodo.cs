using System;

namespace SistemaExpresiones.Entidades
{
    public class Nodo
    {
        public string Valor { get; set; }
        public Nodo Izquierdo { get; set; }
        public Nodo Derecho { get; set; }

        public bool EsHoja => Izquierdo == null && Derecho == null;
        public bool EsInterno => !EsHoja;
        public bool TieneDosHijos => Izquierdo != null && Derecho != null;

        // Crea un nodo sin hijos.
        public Nodo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException("El valor del nodo no puede estar vacío.");
            }

            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }

        // Crea un nodo con hijo izquierdo y derecho.
        public Nodo(string valor, Nodo izquierdo, Nodo derecho)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException("El valor del nodo no puede estar vacío.");
            }

            Valor = valor;
            Izquierdo = izquierdo;
            Derecho = derecho;
        }
    }
}
