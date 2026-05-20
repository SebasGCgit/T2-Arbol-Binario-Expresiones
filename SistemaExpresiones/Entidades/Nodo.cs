// ============================================================
// INTEGRANTE 2 — Encargado del Árbol Binario
// CARPETA: Entidades/
// ARCHIVO: Nodo.cs
//
// Esta clase representa un nodo del árbol binario.
// Puedes agregar propiedades o métodos si los necesitas,
// pero NO cambies los nombres que ya están aquí porque
// el resto del proyecto los usa.
// =============================================================

namespace SistemaExpresiones.Entidades
{
    public class Nodo
    {
        // Valor del nodo: puede ser un número ("5") o un operador ("+")
        public string Valor { get; set; }

        // Hijo izquierdo y derecho del árbol
        public Nodo Izquierdo { get; set; }
        public Nodo Derecho   { get; set; }

        // Un nodo es hoja si no tiene hijos (es un operando/número)
        public bool EsHoja => Izquierdo == null && Derecho == null;

        // Constructor
        public Nodo(string valor)
        {
            Valor     = valor;
            Izquierdo = null;
            Derecho   = null;
        }
    }
}
