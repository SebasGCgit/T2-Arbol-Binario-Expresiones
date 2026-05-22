using SistemaExpresiones.Entidades;
using SistemaExpresiones.Estructuras;
using SistemaExpresiones.Logica;
using System;

namespace SistemaExpresiones.Interfaz
{
    public class Menu
    {
        // Árbol actual cargado en el sistema
        private ArbolExpresion _arbol;

        // Expresión actual en texto
        private string _expresionActual;

        // Parser
        private Parser _parser;

        // ==========================================================
        // HISTORIAL DE EXPRESIONES
        // ==========================================================
        private string[] _historial = new string[50];
        private int _cantidadHistorial = 0;

        public Menu()
        {
            _arbol = new ArbolExpresion();
            _expresionActual = "";
            _parser = new Parser();
        }

        // ==========================================================
        // MÉTODO PRINCIPAL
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
                        MostrarHistorial();
                        break;

                    case "5":
                        MostrarAyuda();
                        break;

                    case "0":
                        continuar = false;
                        Consola.Escribir("Hasta luego.");
                        break;

                    default:
                        Consola.EscribirError("Opción no válida.");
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

            Consola.EscribirTitulo("SISTEMA DE EXPRESIONES MATEMÁTICAS");

            if (_expresionActual != "")
            {
                Consola.Escribir("Expresión actual: " + _expresionActual);
            }

            Consola.EscribirSeparador();

            Consola.Escribir("[1] Ingresar expresión");
            Consola.Escribir("[2] Mostrar árbol");
            Consola.Escribir("[3] Evaluar expresión");
            Consola.Escribir("[4] Mostrar historial");
            Consola.Escribir("[5] Ayuda");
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

            Console.Write("Ingrese la expresión: ");

            string expresion = Console.ReadLine();

            ResultadoParseo resultado = _parser.Parsear(expresion);

            if (resultado.Exitoso)
            {
                _arbol = resultado.Arbol;
                _expresionActual = expresion;

                Consola.EscribirExito(resultado.Mensaje);

                // Guardar en historial
                _historial[_cantidadHistorial] = expresion;
                _cantidadHistorial++;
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

            Consola.Escribir("Expresión: " + _expresionActual);

            Consola.EscribirSeparador();

            MostrarNodo(_arbol.Raiz, 0);

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR NODO (RECURSIVO)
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

            Consola.Escribir("Expresión: " + _expresionActual);

            Consola.EscribirSeparador();

            try
            {
                double resultado = _arbol.Evaluar();

                Consola.EscribirExito("Resultado: " + resultado);
            }
            catch (DivideByZeroException)
            {
                Consola.EscribirError("División por cero.");
            }
            catch (NotImplementedException)
            {
                Consola.EscribirError("El método Evaluar() no está implementado.");
            }

            Consola.Pausa();
        }

        // ==========================================================
        // MOSTRAR HISTORIAL
        // ==========================================================
        private void MostrarHistorial()
        {
            Consola.LimpiarPantalla();

            Consola.EscribirTitulo("HISTORIAL");

            if (_cantidadHistorial == 0)
            {
                Consola.EscribirError("No hay expresiones guardadas.");
            }
            else
            {
                for (int i = 0; i < _cantidadHistorial; i++)
                {
                    Consola.Escribir((i + 1) + ". " + _historial[i]);
                }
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

            Consola.Escribir("Este sistema permite:");
            Consola.Escribir("");

            Consola.Escribir("• Ingresar expresiones matemáticas");
            Consola.Escribir("• Mostrar árboles binarios");
            Consola.Escribir("• Evaluar expresiones");
            Consola.Escribir("• Guardar historial");

            Consola.Escribir("");
            Consola.Escribir("Ejemplos válidos:");

            Consola.Escribir("  2+3");
            Consola.Escribir("  (4*5)+8");
            Consola.Escribir("  10/(2+3)");

            Consola.Pausa();
        }
    }
}

