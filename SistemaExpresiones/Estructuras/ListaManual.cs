namespace SistemaExpresiones.Estructuras
{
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

    public class ListaManual
    {
        private NodoCadena cabeza;
        private int cantidad;

        // Inicializa la lista vacía.
        public ListaManual()
        {
            cabeza = null;
            cantidad = 0;
        }

        // Agrega un valor al final de la lista.
        public void Agregar(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return;
            }

            NodoCadena nuevoNodo = new NodoCadena(valor);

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

        // Obtiene el valor de una posición específica.
        public string Obtener(int posicion)
        {
            if (posicion < 0 || posicion >= cantidad)
            {
                return null;
            }

            NodoCadena actual = cabeza;
            int indice = 0;

            while (actual != null)
            {
                if (indice == posicion)
                {
                    return actual.Valor;
                }

                actual = actual.Siguiente;
                indice++;
            }

            return null;
        }

        // Retorna la cantidad de elementos de la lista.
        public int Cantidad()
        {
            return cantidad;
        }

        // Verifica si la lista está vacía.
        public bool EstaVacia()
        {
            return cabeza == null;
        }

        // Elimina todos los elementos de la lista.
        public void Limpiar()
        {
            cabeza = null;
            cantidad = 0;
        }

        // Convierte la lista en texto usando un separador.
        public string ATexto(string separador = " ")
        {
            if (EstaVacia())
            {
                return "(vacía)";
            }

            string resultado = "";
            NodoCadena actual = cabeza;

            while (actual != null)
            {
                resultado += actual.Valor;

                if (actual.Siguiente != null)
                {
                    resultado += separador;
                }

                actual = actual.Siguiente;
            }

            return resultado;
        }
    }
}
