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
        // Mensaje normal
        // ==========================================================
        public static void Escribir(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        // ==========================================================
        // TÍTULO
        // ==========================================================
        public static void EscribirTitulo(string titulo)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("══════════════════════════════════════");
            Console.WriteLine("   " + titulo.ToUpper());
            Console.WriteLine("══════════════════════════════════════");

            Console.ResetColor();
        }

        // ==========================================================
        // ERROR
        // ==========================================================
        public static void EscribirError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("✘ ERROR: " + mensaje);

            Console.ResetColor();
        }

        // ==========================================================
        // ÉXITO
        // ==========================================================
        public static void EscribirExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("✔ " + mensaje);

            Console.ResetColor();
        }

        // ==========================================================
        // SEPARADOR
        // ==========================================================
        public static void EscribirSeparador()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.WriteLine("──────────────────────────────────────");

            Console.ResetColor();
        }

        // ==========================================================
        // LIMPIAR PANTALLA
        // ==========================================================
        public static void LimpiarPantalla()
        {
            Console.Clear();
        }

        // ==========================================================
        // PAUSA
        // ==========================================================
        public static void Pausa()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nPresione cualquier tecla para continuar...");

            Console.ResetColor();

            Console.ReadKey(true);
        }

        // ==========================================================
        // INFORMACIÓN
        // ==========================================================
        public static void EscribirInfo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine("➜ " + mensaje);

            Console.ResetColor();
        }

        // ==========================================================
        // MENÚ
        // ==========================================================
        public static void EscribirMenu()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("1. Ingresar expresión");
            Console.WriteLine("2. Mostrar árbol");
            Console.WriteLine("3. Evaluar expresión");
            Console.WriteLine("4. Recorridos");
            Console.WriteLine("5. Salir");

            Console.ResetColor();
        }

        // ==========================================================
        // PEDIR DATO
        // ==========================================================
        public static string LeerTexto(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write(mensaje);

            Console.ResetColor();

            return Console.ReadLine();
        }

        // ==========================================================
        // PEDIR ENTERO VALIDADO
        // ==========================================================
        public static int LeerEntero(string mensaje)
        {
            int numero;

            do
            {
                Console.Write(mensaje);

            } while (!int.TryParse(Console.ReadLine(), out numero));

            return numero;
        }
    }
}
