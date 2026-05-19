// ============================================================
// INTEGRANTE 1 — Líder e Integrador del Proyecto
// ARCHIVO: Program.cs
//
// Este es el punto de entrada del sistema.
// Solo inicia el programa y llama al menú principal.
//
// NO pongas lógica del negocio aquí.
// Cada integrante trabaja en su carpeta correspondiente.
//
// Cuando todos hayan terminado su parte, tú unes el código
// final, resuelves conflictos de GitHub y verificas que
// todo compile y funcione correctamente.
// ============================================================

using SistemaExpresiones.Interfaz;

namespace SistemaExpresiones
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear el menú principal e iniciar el sistema
            Menu menu = new Menu();
            menu.Ejecutar();
        }
    }
}
