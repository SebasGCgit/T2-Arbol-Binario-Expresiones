using System;

namespace SistemaExpresiones.Interfaz
{
    public class Consola
    {
        // Escribe un mensaje normal.
        public static void Escribir(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        // Escribe un título destacado.
        public static void EscribirTitulo(string titulo)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine("   " + titulo.ToUpper());
            Console.WriteLine("══════════════════════════════════════════════════");

            Console.ResetColor();
        }

        // Escribe un mensaje de error.
        public static void EscribirError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("✘ ERROR: " + mensaje);

            Console.ResetColor();
        }

        // Escribe un mensaje de éxito.
        public static void EscribirExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("✔ " + mensaje);

            Console.ResetColor();
        }

        // Escribe una línea separadora.
        public static void EscribirSeparador()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.WriteLine("──────────────────────────────────────");

            Console.ResetColor();
        }

        // Limpia la pantalla de la consola.
        public static void LimpiarPantalla()
        {
            Console.Clear();
        }

        // Detiene la consola hasta que el usuario presione una tecla.
        public static void Pausa()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nPresione cualquier tecla para continuar...");

            Console.ResetColor();

            Console.ReadKey(true);
        }

        // Escribe un mensaje informativo.
        public static void EscribirInfo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Blue;

            Console.WriteLine("➜ " + mensaje);

            Console.ResetColor();
        }

        // Escribe las opciones principales del menú.
        public static void EscribirMenu()
        {
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("[1] Ingresar nueva expresión");
            Console.WriteLine("[2] Visualizar árbol de expresión actual");
            Console.WriteLine("[3] Evaluar expresión");
            Console.WriteLine("[4] Convertir a notación Prefija");
            Console.WriteLine("[5] Convertir a notación Postfija");
            Console.WriteLine("[6] Mostrar altura del árbol");
            Console.WriteLine("[7] Mostrar estadísticas del árbol");
            Console.WriteLine("[8] Ver historial de expresiones");
            Console.WriteLine("[9] Ayuda - Operadores y sintaxis válida");
            Console.WriteLine("[0] Salir");

            Console.ResetColor();
        }

        // Lee un texto ingresado por el usuario.
        public static string LeerTexto(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write(mensaje);

            Console.ResetColor();

            return Console.ReadLine();
        }

        // Lee un número entero válido.
        public static int LeerEntero(string mensaje)
        {
            int numero;
            bool esValido;

            do
            {
                Console.Write(mensaje);
                esValido = int.TryParse(Console.ReadLine(), out numero);

                if (!esValido)
                {
                    EscribirError("Debe ingresar un número entero válido.");
                }

            } while (!esValido);

            return numero;
        }
    }
}