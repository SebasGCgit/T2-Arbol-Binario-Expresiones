// ============================================================
// INTEGRANTE 4 — Encargado de Consola y Funcionalidades
// CARPETA: Interfaz/
// ARCHIVO: Menu.cs
//
// TU TAREA: Completar e implementar el menú del sistema.
//
// Aquí está la estructura base del menú. Debes:
//   - Diseñar cómo se muestra cada opción
//   - Conectar cada opción con el árbol y el parser
//   - Agregar el historial de expresiones
//   - Agregar la sección de ayuda
//   - Implementar la visualización del árbol
//
// El menú ya tiene las opciones básicas definidas.
// Tú decides el diseño visual y las funcionalidades extra.
// ============================================================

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

        public Menu()
        {
            arbol = new ArbolExpresion();
            expresionActual = "";
            parser = new Parser();
            historial = new ListaManual();
        }

        // Método principal del menú. Mantiene el sistema activo hasta que el usuario elija salir.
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

        // Muestra las opciones principales del sistema.
        private void MostrarOpciones()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("SISTEMA DE ÁRBOLES DE EXPRESIONES MATEMÁTICAS");

            if (expresionActual != "")
            {
                Consola.Escribir("Expresión actual: " + expresionActual);
                Consola.EscribirSeparador();
            }

            Consola.Escribir("[1] Ingresar nueva expresión");
            Consola.Escribir("[2] Visualizar árbol de expresión actual");
            Consola.Escribir("[3] Evaluar expresión");
            Consola.Escribir("[4] Convertir a notación Prefija");
            Consola.Escribir("[5] Convertir a notación Postfija");
            Consola.Escribir("[6] Mostrar altura del árbol");
            Consola.Escribir("[7] Mostrar estadísticas del árbol");
            Consola.Escribir("[8] Ver historial de expresiones");
            Consola.Escribir("[9] Ayuda - Operadores y sintaxis válida");
            Consola.Escribir("[0] Salir");

            Consola.EscribirSeparador();
            Console.Write("Seleccione una opción: ");
        }

        // Permite ingresar una expresión, validarla con el parser y construir el árbol.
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

        // Muestra el árbol de expresión actual en formato textual indentado.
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

        // Evalúa la expresión actual usando el recorrido recursivo del árbol.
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

        // Muestra la notación prefija de la expresión actual.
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

        // Muestra la notación postfija de la expresión actual.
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

        // Muestra la altura del árbol actual.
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

        // Muestra las estadísticas principales del árbol.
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

        // Muestra el historial de expresiones ingresadas correctamente.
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
                for (int i = 0; i < historial.Cantidad(); i++)
                {
                    Consola.Escribir((i + 1) + ". " + historial.Obtener(i));
                }
            }

            Consola.Pausa();
        }

        // Muestra la ayuda de operadores, reglas y ejemplos válidos.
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

        // Verifica si existe un árbol cargado antes de usar opciones que lo requieren.
        private bool ExisteArbolCargado()
        {
            if (arbol == null || arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada. Use la opción [1] primero.");
                return false;
            }

            return true;
        }

        // Muestra los elementos de una ListaManual usando numeración.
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
