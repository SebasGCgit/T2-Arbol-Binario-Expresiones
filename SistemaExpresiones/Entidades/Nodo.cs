// ============================================================
// INTEGRANTE 2 — Encargado del Árbol Binario
// CARPETA: Entidades/
// ARCHIVO: Nodo.cs
//
// Esta clase representa un nodo del árbol binario.
// Puedes agregar propiedades o métodos si los necesitas,
// pero NO cambies los nombres que ya están aquí porque
// el resto del proyecto los usa.
// ============================================================

namespace SistemaExpresiones.Entidades
{
    public class Nodo
    {
        // Valor del nodo: puede ser un número ("5") o un operador ("+").
        public string Valor { get; set; }

        // Referencias a los hijos del árbol binario.
        public Nodo Izquierdo { get; set; }
        public Nodo Derecho { get; set; }

        // Un nodo hoja no tiene hijos; normalmente representa un operando.
        public bool EsHoja => Izquierdo == null && Derecho == null;

        // Un nodo interno es el que tiene al menos un hijo; normalmente representa un operador.
        public bool EsInterno => !EsHoja;

        //Un nodo puede tener ambos hijos
        public bool TieneDosHijos => Izquierdo != null && Derecho != null;
        public Nodo(string valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
        public Nodo(string valor, Nodo izquierdo, Nodo derecho)
        {
            Valor = valor;
            Izquierdo = izquierdo;
            Derecho = derecho;
        }
    }
}
