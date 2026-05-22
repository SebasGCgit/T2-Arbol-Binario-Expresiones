using System;
using SistemaExpresiones.Estructuras;
using SistemaExpresiones.Logica;

namespace SistemaExpresiones.Interfaz
{
    public class Menu
    {
        private ArbolExpresion arbol;
        private string expresionActual;
        private Parser parser;
        private ListaManual historial;

        // Inicializa el menú principal.
        public Menu()
        {
            arbol = new ArbolExpresion();
            expresionActual = "";
            parser = new Parser();
            historial = new ListaManual();
        }

        // Ejecuta el menú principal del sistema.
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
                        Consola.EscribirExito("Gracias por usar el sistema. Hasta luego.");
                        break;

                    default:
                        Consola.EscribirError("Opción no válida. Intente nuevamente.");
                        Consola.Pausa();
                        break;
                }
            }
        }

        private void MostrarOpciones()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("SISTEMA DE ÁRBOLES DE EXPRESIONES MATEMÁTICAS");

            if (expresionActual != "")
            {
                Consola.Escribir("Expresión actual: " + expresionActual);
                Consola.EscribirSeparador();
            }

            Consola.EscribirMenu();
            Consola.EscribirSeparador();

            Console.Write("Seleccione una opción: ");
        }

        private void IngresarExpresion()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("INGRESAR NUEVA EXPRESIÓN");

            string expresion = Consola.LeerTexto("Ingrese la expresión: ");

            ResultadoParseo resultado = parser.Parsear(expresion);

            if (resultado.Exitoso)
            {
                arbol = resultado.Arbol;
                expresionActual = expresion;
                historial.Agregar(expresion);

                Consola.EscribirExito(resultado.Mensaje);
            }
            else
            {
                Consola.EscribirError(resultado.Mensaje);
            }

            Consola.Pausa();
        }

        private void MostrarArbol()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("ÁRBOL DE EXPRESIÓN");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión: " + expresionActual);
            Consola.EscribirSeparador();
            Consola.Escribir(arbol.ObtenerVisualizacionIndentada());

            Consola.Pausa();
        }

        private void EvaluarExpresion()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("EVALUAR EXPRESIÓN");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión: " + expresionActual);
            Consola.EscribirSeparador();

            try
            {
                ListaManual pasos = arbol.ObtenerPasosEvaluacion();

                Consola.Escribir("Evaluación paso a paso:");
                MostrarLista(pasos);

                Consola.EscribirSeparador();

                double resultado = arbol.Evaluar();
                Consola.EscribirExito("Resultado final: " + resultado);
            }
            catch (DivideByZeroException ex)
            {
                Consola.EscribirError(ex.Message);
            }
            catch (Exception ex)
            {
                Consola.EscribirError(ex.Message);
            }

            Consola.Pausa();
        }

        private void MostrarPrefija()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("NOTACIÓN PREFIJA");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión infija original: " + expresionActual);
            Consola.Escribir("Notación prefija: " + arbol.ObtenerPrefija());

            Consola.Pausa();
        }

        private void MostrarPostfija()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("NOTACIÓN POSTFIJA");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión infija original: " + expresionActual);
            Consola.Escribir("Notación postfija: " + arbol.ObtenerPostfija());

            Consola.Pausa();
        }

        private void MostrarAltura()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("ALTURA DEL ÁRBOL");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión: " + expresionActual);
            Consola.Escribir("Altura del árbol: " + arbol.ObtenerAltura());

            Consola.Pausa();
        }

        private void MostrarEstadisticas()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("ESTADÍSTICAS DEL ÁRBOL");

            if (!ExisteArbolCargado())
            {
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión: " + expresionActual);
            Consola.EscribirSeparador();
            Consola.Escribir(arbol.ObtenerEstadisticasTexto());

            Consola.EscribirSeparador();
            Consola.Escribir("Subexpresiones encontradas:");
            MostrarLista(arbol.ObtenerSubexpresiones());

            Consola.Pausa();
        }

        private void MostrarHistorial()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("HISTORIAL DE EXPRESIONES");

            if (historial.EstaVacia())
            {
                Consola.EscribirInfo("No hay expresiones guardadas.");
            }
            else
            {
                MostrarLista(historial);
            }

            Consola.Pausa();
        }

        private void MostrarAyuda()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("AYUDA - SINTAXIS DE EXPRESIONES");

            Consola.Escribir("Operadores soportados:");
            Consola.Escribir("+  Suma");
            Consola.Escribir("-  Resta");
            Consola.Escribir("*  Multiplicación");
            Consola.Escribir("/  División");
            Consola.Escribir("^  Potencia");

            Consola.EscribirSeparador();

            Consola.Escribir("Reglas:");
            Consola.Escribir("• Use números enteros o decimales.");
            Consola.Escribir("• Use paréntesis para agrupar operaciones.");
            Consola.Escribir("• No escriba dos operadores seguidos.");
            Consola.Escribir("• No deje la expresión vacía.");
            Consola.Escribir("• No use operadores no permitidos como %, $, @.");

            Consola.EscribirSeparador();

            Consola.Escribir("Ejemplos válidos:");
            Consola.Escribir("(5 + 3) * 2");
            Consola.Escribir("10 / (2 + 3)");
            Consola.Escribir("((8 - 2) * 3) + 5");
            Consola.Escribir("((5 + 3) * 2) - (8 / (4 - 2))");
            Consola.Escribir("2 ^ 3 + 4");

            Consola.EscribirSeparador();

            Consola.Escribir("Ejemplos inválidos:");
            Consola.Escribir("5 + * 3");
            Consola.Escribir("(5 + 3");
            Consola.Escribir("5 % 2");
            Consola.Escribir("5 +");

            Consola.Pausa();
        }

        private bool ExisteArbolCargado()
        {
            if (arbol == null || arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada. Use la opción [1] primero.");
                return false;
            }

            return true;
        }

        private void MostrarLista(ListaManual lista)
        {
            if (lista == null || lista.EstaVacia())
            {
                Consola.EscribirInfo("No hay elementos para mostrar.");
                return;
            }

            for (int i = 0; i < lista.Cantidad(); i++)
            {
                Consola.Escribir(lista.Obtener(i));
            }
        }
    }
}
