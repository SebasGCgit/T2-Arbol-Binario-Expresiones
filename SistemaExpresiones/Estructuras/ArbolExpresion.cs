using System;
using System.Globalization;
using System.Text;
using SistemaExpresiones.Entidades;

namespace SistemaExpresiones.Estructuras
{
    public class ArbolExpresion
    {
        public Nodo Raiz { get; set; }

        // Inicializa un árbol vacío.
        public ArbolExpresion()
        {
            Raiz = null;
        }

        // Inicializa el árbol con una raíz.
        public ArbolExpresion(Nodo raiz)
        {
            Raiz = raiz;
        }

        // Asigna o reemplaza la raíz del árbol.
        public void AsignarRaiz(Nodo raiz)
        {
            Raiz = raiz;
        }

        // Verifica si el árbol está vacío.
        public bool EstaVacio()
        {
            return Raiz == null;
        }

        // Calcula la altura del árbol.
        public int ObtenerAltura()
        {
            return ObtenerAlturaRecursivo(Raiz);
        }

        private int ObtenerAlturaRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }

            int izquierda = ObtenerAlturaRecursivo(nodo.Izquierdo);
            int derecha = ObtenerAlturaRecursivo(nodo.Derecho);

            return 1 + Math.Max(izquierda, derecha);
        }

        // Cuenta todos los nodos del árbol.
        public int ContarNodosTotales()
        {
            return ContarNodosTotalesRecursivo(Raiz);
        }

        private int ContarNodosTotalesRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }

            return 1 + ContarNodosTotalesRecursivo(nodo.Izquierdo)
                     + ContarNodosTotalesRecursivo(nodo.Derecho);
        }

        // Cuenta todos los operadores del árbol.
        public int ContarOperadores()
        {
            return ContarOperadoresRecursivo(Raiz);
        }

        private int ContarOperadoresRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }

            int actual = EsOperador(nodo.Valor) ? 1 : 0;

            return actual + ContarOperadoresRecursivo(nodo.Izquierdo)
                          + ContarOperadoresRecursivo(nodo.Derecho);
        }

        // Cuenta todos los operandos del árbol.
        public int ContarOperandos()
        {
            return ContarOperandosRecursivo(Raiz);
        }

        private int ContarOperandosRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }

            if (nodo.EsHoja && !EsOperador(nodo.Valor))
            {
                return 1;
            }

            return ContarOperandosRecursivo(nodo.Izquierdo)
                 + ContarOperandosRecursivo(nodo.Derecho);
        }

        // Cuenta cuántas veces aparece un operador específico.
        public int ContarOperador(string operador)
        {
            return ContarOperadorRecursivo(Raiz, operador);
        }

        private int ContarOperadorRecursivo(Nodo nodo, string operador)
        {
            if (nodo == null)
            {
                return 0;
            }

            int actual = nodo.Valor == operador ? 1 : 0;

            return actual + ContarOperadorRecursivo(nodo.Izquierdo, operador)
                          + ContarOperadorRecursivo(nodo.Derecho, operador);
        }

        // Realiza el recorrido PreOrden del árbol.
        public ListaManual RecorridoPreOrden()
        {
            ListaManual resultado = new ListaManual();
            RecorridoPreOrdenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoPreOrdenRecursivo(Nodo nodo, ListaManual resultado)
        {
            if (nodo == null)
            {
                return;
            }

            resultado.Agregar(nodo.Valor);
            RecorridoPreOrdenRecursivo(nodo.Izquierdo, resultado);
            RecorridoPreOrdenRecursivo(nodo.Derecho, resultado);
        }

        // Realiza el recorrido InOrden del árbol.
        public ListaManual RecorridoInOrden()
        {
            ListaManual resultado = new ListaManual();
            RecorridoInOrdenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoInOrdenRecursivo(Nodo nodo, ListaManual resultado)
        {
            if (nodo == null)
            {
                return;
            }

            RecorridoInOrdenRecursivo(nodo.Izquierdo, resultado);
            resultado.Agregar(nodo.Valor);
            RecorridoInOrdenRecursivo(nodo.Derecho, resultado);
        }

        // Realiza el recorrido PostOrden del árbol.
        public ListaManual RecorridoPostOrden()
        {
            ListaManual resultado = new ListaManual();
            RecorridoPostOrdenRecursivo(Raiz, resultado);
            return resultado;
        }

        private void RecorridoPostOrdenRecursivo(Nodo nodo, ListaManual resultado)
        {
            if (nodo == null)
            {
                return;
            }

            RecorridoPostOrdenRecursivo(nodo.Izquierdo, resultado);
            RecorridoPostOrdenRecursivo(nodo.Derecho, resultado);
            resultado.Agregar(nodo.Valor);
        }

        // Devuelve la expresión en notación prefija.
        public string ObtenerPrefija()
        {
            return RecorridoPreOrden().ATexto(" ");
        }

        // Devuelve la expresión en notación postfija.
        public string ObtenerPostfija()
        {
            return RecorridoPostOrden().ATexto(" ");
        }

        // Devuelve la expresión infija con paréntesis.
        public string ObtenerInfijaConParentesis()
        {
            if (Raiz == null)
            {
                return "(árbol vacío)";
            }

            return ObtenerInfijaConParentesisRecursivo(Raiz);
        }

        private string ObtenerInfijaConParentesisRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                return "";
            }

            if (nodo.EsHoja)
            {
                return nodo.Valor;
            }

            string izquierda = ObtenerInfijaConParentesisRecursivo(nodo.Izquierdo);
            string derecha = ObtenerInfijaConParentesisRecursivo(nodo.Derecho);

            return "(" + izquierda + " " + nodo.Valor + " " + derecha + ")";
        }

        // Evalúa la expresión representada por el árbol.
        public double Evaluar()
        {
            if (Raiz == null)
            {
                throw new InvalidOperationException("No hay árbol cargado para evaluar.");
            }

            return EvaluarRecursivo(Raiz);
        }

        private double EvaluarRecursivo(Nodo nodo)
        {
            if (nodo == null)
            {
                throw new InvalidOperationException("Nodo inválido dentro del árbol.");
            }

            if (nodo.EsHoja)
            {
                return double.Parse(nodo.Valor, CultureInfo.InvariantCulture);
            }

            double izquierdo = EvaluarRecursivo(nodo.Izquierdo);
            double derecho = EvaluarRecursivo(nodo.Derecho);

            switch (nodo.Valor)
            {
                case "+":
                    return izquierdo + derecho;

                case "-":
                    return izquierdo - derecho;

                case "*":
                    return izquierdo * derecho;

                case "/":
                    if (Math.Abs(derecho) < 0.0000001)
                    {
                        throw new DivideByZeroException("No se puede dividir entre cero.");
                    }

                    return izquierdo / derecho;

                case "^":
                    return Math.Pow(izquierdo, derecho);

                default:
                    throw new InvalidOperationException("Operador no reconocido: " + nodo.Valor);
            }
        }

        // Devuelve los pasos de evaluación de la expresión.
        public ListaManual ObtenerPasosEvaluacion()
        {
            ListaManual pasos = new ListaManual();
            int numeroPaso = 1;

            ObtenerPasosEvaluacionRecursivo(Raiz, pasos, ref numeroPaso);

            return pasos;
        }

        private double ObtenerPasosEvaluacionRecursivo(Nodo nodo, ListaManual pasos, ref int numeroPaso)
        {
            if (nodo == null)
            {
                throw new InvalidOperationException("Nodo inválido dentro del árbol.");
            }

            if (nodo.EsHoja)
            {
                return double.Parse(nodo.Valor, CultureInfo.InvariantCulture);
            }

            double izquierdo = ObtenerPasosEvaluacionRecursivo(nodo.Izquierdo, pasos, ref numeroPaso);
            double derecho = ObtenerPasosEvaluacionRecursivo(nodo.Derecho, pasos, ref numeroPaso);
            double resultado;

            switch (nodo.Valor)
            {
                case "+":
                    resultado = izquierdo + derecho;
                    break;

                case "-":
                    resultado = izquierdo - derecho;
                    break;

                case "*":
                    resultado = izquierdo * derecho;
                    break;

                case "/":
                    if (Math.Abs(derecho) < 0.0000001)
                    {
                        throw new DivideByZeroException("No se puede dividir entre cero.");
                    }

                    resultado = izquierdo / derecho;
                    break;

                case "^":
                    resultado = Math.Pow(izquierdo, derecho);
                    break;

                default:
                    throw new InvalidOperationException("Operador no reconocido: " + nodo.Valor);
            }

            pasos.Agregar("Paso " + numeroPaso + ": " + izquierdo.ToString(CultureInfo.InvariantCulture)
                + " " + nodo.Valor + " " + derecho.ToString(CultureInfo.InvariantCulture)
                + " = " + resultado.ToString(CultureInfo.InvariantCulture));

            numeroPaso++;

            return resultado;
        }

        // Devuelve las subexpresiones del árbol.
        public ListaManual ObtenerSubexpresiones()
        {
            ListaManual resultado = new ListaManual();
            ObtenerSubexpresionesRecursivo(Raiz, resultado);
            return resultado;
        }

        private string ObtenerSubexpresionesRecursivo(Nodo nodo, ListaManual resultado)
        {
            if (nodo == null)
            {
                return "";
            }

            if (nodo.EsHoja)
            {
                return nodo.Valor;
            }

            string izquierda = ObtenerSubexpresionesRecursivo(nodo.Izquierdo, resultado);
            string derecha = ObtenerSubexpresionesRecursivo(nodo.Derecho, resultado);
            string subexpresion = "(" + izquierda + " " + nodo.Valor + " " + derecha + ")";

            resultado.Agregar(subexpresion);

            return subexpresion;
        }

        // Devuelve el árbol en formato indentado.
        public string ObtenerVisualizacionIndentada()
        {
            if (Raiz == null)
            {
                return "(árbol vacío)";
            }

            StringBuilder sb = new StringBuilder();
            ConstruirVisualizacionIndentada(Raiz, "", true, sb);

            return sb.ToString();
        }

        private void ConstruirVisualizacionIndentada(Nodo nodo, string prefijo, bool esUltimo, StringBuilder sb)
        {
            if (nodo == null)
            {
                return;
            }

            sb.Append(prefijo);
            sb.Append(esUltimo ? "└── " : "├── ");
            sb.AppendLine(nodo.Valor);

            string nuevoPrefijo = prefijo + (esUltimo ? "    " : "│   ");

            if (nodo.Izquierdo != null || nodo.Derecho != null)
            {
                ConstruirVisualizacionIndentada(nodo.Izquierdo, nuevoPrefijo, false, sb);
                ConstruirVisualizacionIndentada(nodo.Derecho, nuevoPrefijo, true, sb);
            }
        }

        // Devuelve las estadísticas principales del árbol.
        public string ObtenerEstadisticasTexto()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine(" ESTADÍSTICAS DE LA EXPRESIÓN");
            sb.AppendLine("═══════════════════════════════════════");
            sb.AppendLine("Altura del árbol: " + ObtenerAltura());
            sb.AppendLine("Total de nodos: " + ContarNodosTotales());
            sb.AppendLine("Nodos operadores: " + ContarOperadores());
            sb.AppendLine("Nodos operandos: " + ContarOperandos());
            sb.AppendLine();
            sb.AppendLine("Conteo por operador:");
            sb.AppendLine("Suma (+): " + ContarOperador("+"));
            sb.AppendLine("Resta (-): " + ContarOperador("-"));
            sb.AppendLine("Multiplicación (*): " + ContarOperador("*"));
            sb.AppendLine("División (/): " + ContarOperador("/"));
            sb.AppendLine("Potencia (^): " + ContarOperador("^"));
            sb.AppendLine("═══════════════════════════════════════");

            return sb.ToString();
        }

        private bool EsOperador(string valor)
        {
            return valor == "+" || valor == "-" || valor == "*" || valor == "/" || valor == "^";
        }
    }
}

