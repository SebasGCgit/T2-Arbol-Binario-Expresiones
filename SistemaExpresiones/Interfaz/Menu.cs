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
        // Árbol actual cargado en el sistema
        private ArbolExpresion _arbol;

        // Expresión actual en texto (para mostrarla)
        private string _expresionActual;

        // Parser que convierte texto en árbol
        private Parser _parser;

        // ==========================================================
        // TODO — Historial de expresiones
        //
        // Necesitas guardar las expresiones que el usuario ingresa.
        // NO uses List<T>. Puedes usar una ListaManual o un arreglo
        // simple con un contador de cuántas hay.
        //
        // Ejemplo con arreglo:
        //   private string[] _historial = new string[50];
        //   private int _cantidadHistorial = 0;
        // ==========================================================
        // (declara tu historial aquí)

        public Menu()
        {
            _arbol = new ArbolExpresion();
            _expresionActual = "";
            _parser = new Parser();
        }

        // ==========================================================
        // Método principal — Program.cs llama a este método.
        // Contiene el bucle del menú. NO cambies el nombre.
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
                    case "0":
                        continuar = false;
                        Consola.Escribir("Hasta luego.");
                        break;
                    default:
                        Consola.EscribirError("Opción no válida. Intente de nuevo.");
                        Consola.Pausa();
                        break;

                        // TODO — Agrega más casos según las opciones que diseñes:
                        // case "4": ConvertirPrefija();  break;
                        // case "5": ConvertirPostfija(); break;
                        // case "6": MostrarAltura();     break;
                        // case "7": MostrarEstadisticas(); break;
                        // case "8": MostrarHistorial();  break;
                        // case "9": MostrarAyuda();      break;
                }
            }
        }

        // ==========================================================
        // Muestra las opciones del menú en pantalla
        // TODO: Personaliza el diseño visual como prefieras
        // ==========================================================
        private void MostrarOpciones()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("SISTEMA DE EXPRESIONES MATEMÁTICAS");

            // Muestra la expresión actual si hay una cargada
            if (_expresionActual != "")
                Consola.Escribir("Expresión actual: " + _expresionActual);

            Consola.EscribirSeparador();

            // Opciones base — TODO: agrega más opciones aquí
            Consola.Escribir("[1] Ingresar expresión");
            Consola.Escribir("[2] Mostrar árbol");
            Consola.Escribir("[3] Evaluar expresión");
            Consola.Escribir("[0] Salir");

            // TODO: descomenta y agrega tus opciones extra:
            // Consola.Escribir("[4] Notación Prefija");
            // Consola.Escribir("[5] Notación Postfija");
            // Consola.Escribir("[6] Altura del árbol");
            // Consola.Escribir("[7] Estadísticas");
            // Consola.Escribir("[8] Historial");
            // Consola.Escribir("[9] Ayuda");

            Consola.EscribirSeparador();
            Console.Write("Seleccione una opción: ");
        }

        // ==========================================================
        // Opción 1 — Pide una expresión al usuario y la parsea
        // TODO: Agregar la expresión al historial después de parsear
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

                // TODO: Agregar 'expresion' al historial aquí
            }
            else
            {
                Consola.EscribirError(resultado.Mensaje);
            }

            Consola.Pausa();
        }

        // ==========================================================
        // Opción 2 — Muestra el árbol cargado
        // TODO: Implementar una visualización gráfica del árbol.
        //       Puede ser indentada, por niveles o ASCII art.
        //       El Integrante 2 tiene la clase Nodo con Izquierdo
        //       y Derecho que puedes usar aquí.
        // ==========================================================
        private void MostrarArbol()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("ÁRBOL DE EXPRESIÓN");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada. Use la opción [1] primero.");
                Consola.Pausa();
                return;
            }

            Consola.Escribir("Expresión: " + _expresionActual);
            Consola.EscribirSeparador();

            // TODO: Aquí implementa la visualización del árbol.
            // Tienes acceso a _arbol.Raiz (tipo Nodo).
            // Puedes recorrerlo de forma recursiva para imprimirlo.
            Consola.Escribir("(Visualización del árbol pendiente - TODO)");

            Consola.Pausa();
        }

        // ==========================================================
        // Opción 3 — Evalúa la expresión cargada
        // TODO: Conectar con el método Evaluar() del árbol
        //       y mostrar los pasos de evaluación si los implementas.
        // ==========================================================
        private void EvaluarExpresion()
        {
            Consola.LimpiarPantalla();
            Consola.EscribirTitulo("EVALUAR EXPRESIÓN");

            if (_arbol == null || _arbol.EstaVacio())
            {
                Consola.EscribirError("No hay expresión cargada. Use la opción [1] primero.");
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
            catch (System.DivideByZeroException)
            {
                Consola.EscribirError("División por cero en la expresión.");
            }
            catch (System.NotImplementedException)
            {
                Consola.EscribirError("El método Evaluar() todavía no está implementado. (TODO 8)");
            }

            Consola.Pausa();
        }

        // ==========================================================
        // ÁREA LIBRE — Agrega aquí los métodos que necesites
        //
        // Ejemplos de métodos que podrías agregar:
        //   private void ConvertirPrefija()    { ... }
        //   private void ConvertirPostfija()   { ... }
        //   private void MostrarAltura()       { ... }
        //   private void MostrarEstadisticas() { ... }
        //   private void MostrarHistorial()    { ... }
        //   private void MostrarAyuda()        { ... }
        // ==========================================================
    }
}
