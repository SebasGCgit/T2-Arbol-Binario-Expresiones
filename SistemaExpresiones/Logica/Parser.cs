// ============================================================
// INTEGRANTE 3 — Encargado del Parser y Validaciones
// CARPETA: Logica/
// ARCHIVO: Parser.cs
//
// TU TAREA: Implementar los métodos marcados con TODO.
//
// El parser toma una expresión en notación INFIJA como texto
// (ejemplo: "(5 + 3) * 2") y construye un ArbolExpresion.
//
// REGLA IMPORTANTE:
// No uses Stack<T>, List<T> ni colecciones de .NET.
// Si necesitas una pila para el algoritmo, impleméntala
// manualmente con un arreglo o con nodos propios.
// ============================================================


using System;
using SistemaExpresiones.Entidades;
using SistemaExpresiones.Estructuras;

namespace SistemaExpresiones.Logica
{
   
        public class Parser
        {
            private string expresionActual;
            private int posicionActual;

            public ResultadoParseo Parsear(string expresion)
            {
                if (string.IsNullOrWhiteSpace(expresion))
                {
                    return ResultadoParseo.Error("Expresión vacía. Ingrese una expresión válida.");
                }

                string errorCaracteres = ValidarCaracteres(expresion);
                if (errorCaracteres != "")
                {
                    return ResultadoParseo.Error(errorCaracteres);
                }

                if (!ValidarParentesis(expresion))
                {
                    string errorParentesis = ValidarParentesisConMensaje(expresion);
                    return ResultadoParseo.Error(errorParentesis);
                }

                string errorSintaxis = ValidarSintaxisBasica(expresion);
                if (errorSintaxis != "")
                {
                    return ResultadoParseo.Error(errorSintaxis);
                }

                try
                {
                    expresionActual = expresion;
                    posicionActual = 0;

                    Nodo raiz = ParsearExpresion();

                    SaltarEspacios();

                    if (posicionActual < expresionActual.Length)
                    {
                        return ResultadoParseo.Error(
                            "Símbolo inesperado '" + expresionActual[posicionActual] +
                            "' en la posición " + posicionActual + "."
                        );
                    }

                    ArbolExpresion arbol = new ArbolExpresion();
                    arbol.Raiz = raiz;

                    return ResultadoParseo.Exito(arbol);
                }
                catch (Exception ex)
                {
                    return ResultadoParseo.Error(ex.Message);
                }
            }

            // Nivel 1: suma y resta
            // Ejemplo: 5 + 3 - 2
            private Nodo ParsearExpresion()
            {
                Nodo izquierdo = ParsearTermino();

                while (true)
                {
                    SaltarEspacios();

                    if (Coincidir('+') || Coincidir('-'))
                    {
                        char operador = expresionActual[posicionActual - 1];

                        Nodo derecho = ParsearTermino();

                        Nodo nuevo = new Nodo(operador.ToString());
                        nuevo.Izquierdo = izquierdo;
                        nuevo.Derecho = derecho;

                        izquierdo = nuevo;
                    }
                    else
                    {
                        break;
                    }
                }

                return izquierdo;
            }

            // Nivel 2: multiplicación y división
            // Ejemplo: 5 * 3 / 2
            private Nodo ParsearTermino()
            {
                Nodo izquierdo = ParsearPotencia();

                while (true)
                {
                    SaltarEspacios();

                    if (Coincidir('*') || Coincidir('/'))
                    {
                        char operador = expresionActual[posicionActual - 1];

                        Nodo derecho = ParsearPotencia();

                        Nodo nuevo = new Nodo(operador.ToString());
                        nuevo.Izquierdo = izquierdo;
                        nuevo.Derecho = derecho;

                        izquierdo = nuevo;
                    }
                    else
                    {
                        break;
                    }
                }

                return izquierdo;
            }

            // Nivel 3: potencia
            // Ejemplo: 2 ^ 3
            private Nodo ParsearPotencia()
            {
                Nodo izquierdo = ParsearFactor();

                SaltarEspacios();

                if (Coincidir('^'))
                {
                    Nodo derecho = ParsearPotencia();

                    Nodo nuevo = new Nodo("^");
                    nuevo.Izquierdo = izquierdo;
                    nuevo.Derecho = derecho;

                    return nuevo;
                }

                return izquierdo;
            }

            // Nivel 4: números y paréntesis
            private Nodo ParsearFactor()
            {
                SaltarEspacios();

                if (posicionActual >= expresionActual.Length)
                {
                    throw new Exception("Se esperaba un número o paréntesis en la posición " + posicionActual + ".");
                }

                if (Coincidir('('))
                {
                    Nodo nodo = ParsearExpresion();

                    SaltarEspacios();

                    if (!Coincidir(')'))
                    {
                        throw new Exception("Falta cerrar paréntesis en la posición " + posicionActual + ".");
                    }

                    return nodo;
                }

                if (char.IsDigit(expresionActual[posicionActual]) || expresionActual[posicionActual] == '.')
                {
                    return ParsearNumero();
                }

                throw new Exception(
                    "Se esperaba un número o '(' en la posición " + posicionActual +
                    ", pero se encontró '" + expresionActual[posicionActual] + "'."
                );
            }

            private Nodo ParsearNumero()
            {
                int inicio = posicionActual;
                bool tienePunto = false;

                while (posicionActual < expresionActual.Length &&
                      (char.IsDigit(expresionActual[posicionActual]) || expresionActual[posicionActual] == '.'))
                {
                    if (expresionActual[posicionActual] == '.')
                    {
                        if (tienePunto)
                        {
                            throw new Exception("Número decimal inválido en la posición " + posicionActual + ".");
                        }

                        tienePunto = true;
                    }

                    posicionActual++;
                }

                string numero = expresionActual.Substring(inicio, posicionActual - inicio);

                if (numero == ".")
                {
                    throw new Exception("Número inválido en la posición " + inicio + ".");
                }

                return new Nodo(numero);
            }

            private bool Coincidir(char esperado)
            {
                SaltarEspacios();

                if (posicionActual < expresionActual.Length && expresionActual[posicionActual] == esperado)
                {
                    posicionActual++;
                    return true;
                }

                return false;
            }

            private void SaltarEspacios()
            {
                while (posicionActual < expresionActual.Length && char.IsWhiteSpace(expresionActual[posicionActual]))
                {
                    posicionActual++;
                }
            }

            // Validaciones generales
            private string ValidarCaracteres(string expresion)
            {
                for (int i = 0; i < expresion.Length; i++)
                {
                    char caracter = expresion[i];

                    if (!char.IsDigit(caracter) &&
                        caracter != '.' &&
                        caracter != '+' &&
                        caracter != '-' &&
                        caracter != '*' &&
                        caracter != '/' &&
                        caracter != '^' &&
                        caracter != '(' &&
                        caracter != ')' &&
                        !char.IsWhiteSpace(caracter))
                    {
                        return "Carácter inválido '" + caracter + "' en la posición " + i + ".";
                    }
                }

                return "";
            }

            private string ValidarParentesisConMensaje(string expresion)
            {
                int contador = 0;

                for (int i = 0; i < expresion.Length; i++)
                {
                    if (expresion[i] == '(')
                    {
                        contador++;
                    }
                    else if (expresion[i] == ')')
                    {
                        contador--;

                        if (contador < 0)
                        {
                            return "Paréntesis de cierre sin apertura en la posición " + i + ".";
                        }
                    }
                }

                if (contador != 0)
                {
                    return "Paréntesis desbalanceados. Falta cerrar un paréntesis.";
                }

                return "";
            }

            private bool ValidarParentesis(string expresion)
            {
                return ValidarParentesisConMensaje(expresion) == "";
            }

            private string ValidarSintaxisBasica(string expresion)
            {
                char anterior = '\0';
                int posicionAnterior = -1;

                for (int i = 0; i < expresion.Length; i++)
                {
                    char actual = expresion[i];

                    if (char.IsWhiteSpace(actual))
                    {
                        continue;
                    }

                    if (EsOperador(actual))
                    {
                        if (anterior == '\0')
                        {
                            return "La expresión no puede iniciar con el operador '" + actual +
                                   "' en la posición " + i + ".";
                        }

                        if (EsOperador(anterior))
                        {
                            return "Hay dos operadores seguidos cerca de la posición " +
                                   posicionAnterior + " y " + i + ".";
                        }

                        if (anterior == '(')
                        {
                            return "No puede haber un operador después de '(' en la posición " + i + ".";
                        }
                    }

                    if (actual == ')')
                    {
                        if (EsOperador(anterior))
                        {
                            return "No puede cerrar paréntesis después de un operador en la posición " + i + ".";
                        }

                        if (anterior == '(')
                        {
                            return "Paréntesis vacío en la posición " + posicionAnterior + ".";
                        }
                    }

                    if (actual == '(')
                    {
                        if (char.IsDigit(anterior) || anterior == ')')
                        {
                            return "Falta un operador antes de '(' en la posición " + i + ".";
                        }
                    }

                    if (char.IsDigit(actual))
                    {
                        if (anterior == ')')
                        {
                            return "Falta un operador después de ')' en la posición " + i + ".";
                        }
                    }

                    anterior = actual;
                    posicionAnterior = i;
                }

                if (EsOperador(anterior))
                {
                    return "La expresión no puede terminar con un operador en la posición " +
                           posicionAnterior + ".";
                }

                return "";
            }

            private bool EsOperador(char caracter)
            {
                return ObtenerPrecedencia(caracter) > 0;
            }

            private int ObtenerPrecedencia(char operador)
            {
                if (operador == '+' || operador == '-')
                {
                    return 1;
                }

                if (operador == '*' || operador == '/')
                {
                    return 2;
                }

                if (operador == '^')
                {
                    return 3;
                }

                return 0;
            }
        }
    }
