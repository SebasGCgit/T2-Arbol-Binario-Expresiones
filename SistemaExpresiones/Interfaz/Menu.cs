using SistemaExpresiones.Entidades;
using SistemaExpresiones.Estructuras;
using SistemaExpresiones.Logica;
using System;

using System;
using SistemaExpresiones.Estructuras;

using System;
using SistemaExpresiones.Estructuras;

namespace SistemaExpresiones.Interfaz
{
    public class Menu
    {
        // ==========================================================
        // ATRIBUTOS
        // ==========================================================
        private ArbolExpresion _arbol;
        private string _expresionActual;
        private Parser _parser;

        // LISTA ENLAZADA PARA HISTORIAL
        private ListaHistorial _historial;

        // ==========================================================
        // CONSTRUCTOR
        // ==========================================================
        public Menu()
        {
            _arbol = new ArbolExpresion();
            _expresionActual = "";
            _parser = new Parser();

            _historial = new ListaHistorial();
        }

        // ==========================================================
        // EJECUTAR MENÚ
        // ==========================================================
        public void Ejecutar()
        {
            bool continuar = true;

            while (continuar)
            {
                MostrarOpciones();

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        IngresarExpresion();
                        break;

                    case "2":
                        MostrarArbol();
                        break;

                    case "3":
                        EvaluarExpresion();
                        break;

                    case "4":
                        MostrarPrefija();
                        break;

                    case "5":
                        MostrarPostfija();
                        break;

                    case "6":
                        MostrarAltura();
                        break;

                    case "7":
                        MostrarEstadisticas();
                        break;

                    case "8":
                        MostrarHistorial();
                        break;

                    case "9":
                        MostrarAyuda();
                        break;

                    case "0":
                        continuar = false;
                        Consola.EscribirExito("Hasta luego.");
                        break;

                    default:
                        Consola.EscribirError("Opción inválida.");
                        break;
                }
            }
        }

        // ==========================================================
        // MOSTRAR OPCIONES
        // ==========================================================
        private void MostrarOpciones()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("SISTEMA DE EXPRESIONES");

            if (_expresionActual != "")
            {
                Consola.EscribirInfo("Expresión actual: " + _expresionActual);
            }

            Consola.EscribirSeparador();

            Consola.Escribir("[1] Ingresar expresión");
            Consola.Escribir("[2] Mostrar árbol");
            Consola.Escribir("[3] Evaluar expresión");
            Consola.Escribir("[4] Convertir a notación Prefija");
            Consola.Escribir("[5] Convertir a notación Postfija");
            Consola.Escribir("[6] Mostrar altura del árbol");
            Consola.Escribir("[7] Mostrar estadísticas");
            Consola.Escribir("[8] Ver historial");
            Consola.Escribir("[9] Ayuda");
            Consola.Escribir("[0] Salir");

            Consola.EscribirSeparador();

            Console.Write("Seleccione una opción: ");
        }

        // ==========================================================
        // INGRESAR EXPRESIÓN
        // ==========================================================
        private void IngresarExpresion()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("INGRESAR EXPRESIÓN");

            string expresion = Consola.LeerTexto("Ingrese la expresión: ");

            ResultadoParseo resultado = _parser.Parsear(expresion);

            if (resultado.Exitoso)
            {
                _arbol = resultado.Arbol;
                _expresionActual = expresion;

                _historial.Agregar(expresion);

                Consola.EscribirExito("Expresión agregada correctamente.");
            }
            else
            {
                Consola.EscribirError(resultado.Mensaje);
            }

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR ÁRBOL
        // ==========================================================
        private void MostrarArbol()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("ÁRBOL DE EXPRESIÓN");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada.");
                Consola.Pausa();
                return;
            }

            MostrarNodo(_arbol.Raiz, 0);

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR NODOS
        // ==========================================================
        private void MostrarNodo(Nodo nodo, int nivel)
        {
            if (nodo == null)
            {
                return;
            }

            MostrarNodo(nodo.Derecho, nivel + 1);

            for (int i = 0; i < nivel; i++)
            {
                Console.Write("    ");
            }

            Console.WriteLine(nodo.Valor);

            MostrarNodo(nodo.Izquierdo, nivel + 1);
        }

        // ==========================================================
        // EVALUAR EXPRESIÓN
        // ==========================================================
        private void EvaluarExpresion()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("EVALUAR EXPRESIÓN");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada.");
                Consola.Pausa();
                return;
            }

            double resultado = _arbol.Evaluar();

            Consola.EscribirExito("Resultado: " + resultado);

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR PREFIJA
        // ==========================================================
        private void MostrarPrefija()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("NOTACIÓN PREFIJA");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión.");
            }
            else
            {
                Consola.Escribir(_arbol.ObtenerPrefija());
            }

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR POSTFIJA
        // ==========================================================
        private void MostrarPostfija()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("NOTACIÓN POSTFIJA");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión.");
            }
            else
            {
                Consola.Escribir(_arbol.ObtenerPostfija());
            }

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR ALTURA
        // ==========================================================
        private void MostrarAltura()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("ALTURA DEL ÁRBOL");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión.");
            }
            else
            {
                Consola.EscribirInfo("Altura: " + _arbol.ObtenerAltura());
            }

            Consola.Pausa();
        }

        // ==========================================================
        // ESTADÍSTICAS
        // ==========================================================
        private void MostrarEstadisticas()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("ESTADÍSTICAS");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión.");
            }
            else
            {
                Consola.Escribir("Expresión: " + _expresionActual);

                Consola.EscribirSeparador();

                Consola.Escribir("Prefija: " + _arbol.ObtenerPrefija());
                Consola.Escribir("Postfija: " + _arbol.ObtenerPostfija());
                Consola.Escribir("Altura: " + _arbol.ObtenerAltura());
            }

            Consola.Pausa();
        }

        // ==========================================================
        // HISTORIAL
        // ==========================================================
        private void MostrarHistorial()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("HISTORIAL");

            if (_historial.EstaVacia())
            {
                Consola.EscribirError("No hay historial.");
            }
            else
            {
                _historial.Mostrar();
            }

            Consola.Pausa();
        }

        // ==========================================================
        // AYUDA
        // ==========================================================
        private void MostrarAyuda()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("AYUDA");

            Consola.Escribir("Ejemplos válidos:");
            Consola.Escribir("");

            Consola.Escribir("2+3");
            Consola.Escribir("(4*5)+8");
            Consola.Escribir("10/(2+3)");

            Consola.Escribir("");

            Consola.Escribir("Operadores:");
            Consola.Escribir("+  -  *  /");

            Consola.Pausa();
        }
    }
}

