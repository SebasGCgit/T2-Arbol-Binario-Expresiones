// ============================================================
// INTEGRANTE 2 — Encargado del Árbol Binario
// CARPETA: Estructuras/
// ARCHIVO: ArbolExpresion.cs
//
// TU TAREA: Implementar todos los métodos marcados con TODO.
// Lee cada comentario antes de implementar.
//
// REGLA IMPORTANTE:
// No uses List<T>, Stack<T>, Dictionary ni ninguna colección
// de .NET. Usa ListaManual (que está en este mismo proyecto)
// o arreglos simples si necesitas estructuras auxiliares.
// ============================================================

using SistemaExpresiones.Entidades;
using SistemaExpresiones.Estructuras;

namespace SistemaExpresiones.Estructuras
{
    public class ArbolExpresion
    {
        // Raíz del árbol. El Parser la asigna cuando construye el árbol.
        public Nodo Raiz { get; set; }

        public ArbolExpresion()
        {
            Raiz = null;
        }

        // Indica si el árbol está vacío (sin expresión cargada)
        public bool EstaVacio()
        {
            return Raiz == null;
        }

        // ==========================================================
        // TODO 1 — ObtenerAltura()
        //
        // Calcula cuántos niveles tiene el árbol.
        // Ejemplo: un solo nodo tiene altura 1.
        // Un árbol vacío tiene altura 0.
        //
        // Pista: usa un método privado recursivo que reciba un Nodo.
        //        En cada llamada, calcula la altura izquierda y derecha,
        //        y retorna 1 + el mayor de los dos.
        // ==========================================================
        public int ObtenerAltura()
        {
            // TODO 1: Implementar este método
            return 0;
        }

        // ==========================================================
        // TODO 2 — ContarNodosTotales()
        //
        // Cuenta cuántos nodos tiene el árbol en total
        // (operadores + operandos).
        //
        // Pista: recorrer todo el árbol recursivamente y
        //        sumar 1 por cada nodo que encuentres.
        // ==========================================================
        public int ContarNodosTotales()
        {
            // TODO 2: Implementar este método
            return 0;
        }

        // ==========================================================
        // TODO 3 — ContarOperadores()
        //
        // Cuenta solo los nodos que son operadores (+, -, *, /, ^).
        // Un operador siempre tiene hijos (no es hoja).
        //
        // Pista: puedes usar nodo.EsHoja para saber si es operando.
        // ==========================================================
        public int ContarOperadores()
        {
            // TODO 3: Implementar este método
            return 0;
        }

        // ==========================================================
        // TODO 4 — ContarOperandos()
        //
        // Cuenta solo los nodos que son números (hojas del árbol).
        // ==========================================================
        public int ContarOperandos()
        {
            // TODO 4: Implementar este método
            return 0;
        }

        // ==========================================================
        // TODO 5 — RecorridoPreOrden()
        //
        // Recorre el árbol en orden: raíz → izquierdo → derecho.
        // Esto produce la NOTACIÓN PREFIJA de la expresión.
        // Ejemplo: (5 + 3) * 2  →  "* + 5 3 2"
        //
        // Retorna una ListaManual con los valores en ese orden.
        // NO uses List<T>.
        // ==========================================================
        public ListaManual RecorridoPreOrden()
        {
            ListaManual resultado = new ListaManual();
            // TODO 5: Implementar el recorrido y llenar 'resultado'
            return resultado;
        }

        // ==========================================================
        // TODO 6 — RecorridoInOrden()
        //
        // Recorre el árbol en orden: izquierdo → raíz → derecho.
        // Esto produce la NOTACIÓN INFIJA de la expresión.
        //
        // Retorna una ListaManual con los valores en ese orden.
        // ==========================================================
        public ListaManual RecorridoInOrden()
        {
            ListaManual resultado = new ListaManual();
            // TODO 6: Implementar el recorrido y llenar 'resultado'
            return resultado;
        }

        // ==========================================================
        // TODO 7 — RecorridoPostOrden()
        //
        // Recorre el árbol en orden: izquierdo → derecho → raíz.
        // Esto produce la NOTACIÓN POSTFIJA (polaca inversa).
        // Ejemplo: (5 + 3) * 2  →  "5 3 + 2 *"
        //
        // Retorna una ListaManual con los valores en ese orden.
        // ==========================================================
        public ListaManual RecorridoPostOrden()
        {
            ListaManual resultado = new ListaManual();
            // TODO 7: Implementar el recorrido y llenar 'resultado'
            return resultado;
        }

        // ==========================================================
        // TODO 8 — Evaluar()
        //
        // Evalúa la expresión matemática y retorna el resultado.
        // Recorre el árbol recursivamente:
        //   - Si el nodo es hoja → convertir su valor a número
        //   - Si el nodo es operador → evaluar izquierdo y derecho,
        //     luego aplicar la operación (+, -, *, /, ^)
        //
        // Pista: usa double.Parse() para convertir strings a número.
        //        Para la potencia (^) usa System.Math.Pow().
        //        Lanza una excepción si hay división por cero.
        // ==========================================================
        public double Evaluar()
        {
            // TODO 8: Implementar este método
            return 0;
        }

        // ==========================================================
        // TODO 9 — ObtenerSubexpresiones()  (OPCIONAL / EXTRA)
        //
        // Recorre el árbol y retorna una ListaManual con cada
        // subexpresión encontrada en formato infijo.
        // Ejemplo para ((5+3)*2)-(8/(4-2)):
        //   "(5 + 3)"
        //   "(5 + 3) * 2"
        //   "(4 - 2)"
        //   "(8 / (4 - 2))"
        //   etc.
        //
        // Pista: recorrer en PostOrden para ir de adentro hacia afuera.
        // ==========================================================
        public ListaManual ObtenerSubexpresiones()
        {
            ListaManual resultado = new ListaManual();
            // TODO 9 (OPCIONAL): Implementar si quieres nota extra
            return resultado;
        }
    }
}
