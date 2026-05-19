// ============================================================
// INTEGRANTE 4 — Encargado de Consola y Funcionalidades
// CARPETA: Interfaz/
// ARCHIVO: Consola.cs
//
// TU TAREA: Implementar los métodos marcados con TODO
// y agregar los que necesites para mejorar la interfaz.
//
// Este archivo centraliza todo lo que se imprime en pantalla.
// El menú y el resto del sistema usan estos métodos para
// mostrar información al usuario.
// ============================================================

using System;

namespace SistemaExpresiones.Interfaz
{
    public class Consola
    {
        // ==========================================================
        // Imprime un mensaje normal (sin formato especial)
        // ==========================================================
        public static void Escribir(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        // ==========================================================
        // TODO 1 — EscribirTitulo(string titulo)
        //
        // Imprime el texto destacado como título.
        // Puedes usar colores, bordes con caracteres o el estilo
        // que prefieras. Este método lo usará el menú.
        //
        // Ejemplo de salida esperada:
        // ══════════════════════════════
        //   SISTEMA DE EXPRESIONES
        // ══════════════════════════════
        // ==========================================================
        public static void EscribirTitulo(string titulo)
        {
            // TODO 1: Dale formato al título como prefieras
            Console.WriteLine(titulo);
        }

        // ==========================================================
        // TODO 2 — EscribirError(string mensaje)
        //
        // Imprime un mensaje de error destacado.
        // Sugerencia: usa Console.ForegroundColor = ConsoleColor.Red
        //             y luego Console.ResetColor() al terminar.
        // ==========================================================
        public static void EscribirError(string mensaje)
        {
            // TODO 2: Mostrar el mensaje como error (con color o símbolo)
            Console.WriteLine("Error: " + mensaje);
        }

        // ==========================================================
        // TODO 3 — EscribirExito(string mensaje)
        //
        // Imprime un mensaje de éxito (verde o con símbolo ✓).
        // ==========================================================
        public static void EscribirExito(string mensaje)
        {
            // TODO 3: Mostrar el mensaje como éxito
            Console.WriteLine(mensaje);
        }

        // ==========================================================
        // TODO 4 — EscribirSeparador()
        //
        // Imprime una línea separadora decorativa.
        // Ejemplo: "──────────────────────────────"
        // ==========================================================
        public static void EscribirSeparador()
        {
            // TODO 4: Diseña el separador que más te guste
            Console.WriteLine("------------------------------");
        }

        // ==========================================================
        // TODO 5 — LimpiarPantalla()
        //
        // Limpia la consola para que el menú se vea ordenado.
        // Usa Console.Clear() o simplemente imprime saltos de línea.
        // ==========================================================
        public static void LimpiarPantalla()
        {
            // TODO 5: Implementar limpieza de pantalla
            Console.Clear();
        }

        // ==========================================================
        // TODO 6 — Pausa()
        //
        // Detiene el programa y espera que el usuario presione
        // una tecla antes de continuar.
        // ==========================================================
        public static void Pausa()
        {
            // TODO 6: Implementar pausa
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey(true);
        }

        // ==========================================================
        // ÁREA LIBRE — Agrega los métodos que necesites
        //
        // Ejemplos de métodos que podrías agregar:
        //   EscribirInfo(string)       → mensaje informativo
        //   EscribirConColor(string, ConsoleColor) → color libre
        //   EscribirArbol(Nodo)        → visualización del árbol
        //   EscribirPasos(...)         → pasos de evaluación
        // ==========================================================
    }
}
