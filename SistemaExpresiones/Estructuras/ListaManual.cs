// ============================================================
// INTEGRANTE 2 — Encargado del Árbol Binario
// CARPETA: Estructuras/
// ARCHIVO: ListaManual.cs
//
// Lista enlazada de cadenas hecha con nodos propios.
// NO usa arrays ni ninguna colección de .NET (sin List<T>,
// sin Stack<T>, sin ArrayList, etc.)
//
// Funciona igual que la lista enlazada del Examen T1:
// cada elemento es un NodoCadena con un Valor y un puntero
// al siguiente nodo.
//
// La usarás para guardar los resultados de los recorridos
// del árbol (PreOrden, InOrden, PostOrden) y el historial.
// ============================================================

namespace SistemaExpresiones.Estructuras
{
    // -----------------------------------------------------------
    // NodoCadena: nodo interno de la lista
    // Guarda un string y apunta al siguiente nodo
    // -----------------------------------------------------------
    internal class NodoCadena
    {
        public string Valor;
        public NodoCadena Siguiente;

        public NodoCadena(string valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    // -----------------------------------------------------------
    // ListaManual: lista enlazada simple de cadenas
    // -----------------------------------------------------------
    public class ListaManual
    {
        private NodoCadena cabeza;
        private int cantidad;

        public ListaManual()
        {
            cabeza = null;
            cantidad = 0;
        }

        // --------------------------------------------------
        // Agrega un valor al final de la lista
        // --------------------------------------------------
        public void Agregar(string valor)
        {
            NodoCadena nuevoNodo = new NodoCadena(valor);

            if (string.IsNullOrWhiteSpace(valor))
            {
                return;
            }

            if (EstaVacia())
            {
                cabeza = nuevoNodo;
                cantidad++;
                return;
            }

            NodoCadena actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
            cantidad++;
        }

        // --------------------------------------------------
        // Retorna el valor en la posición indicada (base 0)
        // Retorna null si la posición no existe
        // --------------------------------------------------
        public string Obtener(int posicion)
        {
            if (posicion < 0 || posicion >= cantidad)
                return null;

            NodoCadena actual = cabeza;
            int indice = 0;

            while (actual != null)
            {
                if (indice == posicion)
                    return actual.Valor;

                actual = actual.Siguiente;
                indice++;
            }

            return null;
        }

        // --------------------------------------------------
        // Retorna cuántos elementos tiene la lista
        // --------------------------------------------------
        public int Cantidad()
        {
            return cantidad;
        }

        // --------------------------------------------------
        // Retorna true si la lista no tiene elementos
        // --------------------------------------------------
        public bool EstaVacia()
        {
            return cabeza == null;
        }

        // --------------------------------------------------
        // Elimina todos los elementos de la lista
        // --------------------------------------------------
        public void Limpiar()
        {
            cabeza = null;
            cantidad = 0;
        }

        // --------------------------------------------------
        // Convierte toda la lista en un solo string
        // separando cada elemento con el separador indicado
        // Ejemplo: "5 3 + 2 *"
        // --------------------------------------------------
        public string ATexto(string separador = " ")
        {
            if (EstaVacia())
                return "(vacía)";

            string resultado = "";
            NodoCadena actual = cabeza;

            while (actual != null)
            {
                resultado += actual.Valor;
                if (actual.Siguiente != null)
                    resultado += separador;

                actual = actual.Siguiente;
            }

            return resultado;
        }
    }
}
