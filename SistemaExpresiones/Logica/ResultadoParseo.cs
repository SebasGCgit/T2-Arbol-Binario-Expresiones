// ============================================================
// INTEGRANTE 3 — Encargado del Parser y Validaciones
// CARPETA: Logica/
// ARCHIVO: ResultadoParseo.cs
//
// Esta clase guarda el resultado de intentar parsear
// una expresión matemática.
// El Menú (Integrante 4) la usa para saber si hubo error
// y qué mensaje mostrar.
//
// Puedes agregar propiedades si las necesitas, pero NO
// elimines las que ya están.
// ============================================================

using SistemaExpresiones.Estructuras;

namespace SistemaExpresiones.Logica
{
    public class ResultadoParseo
    {
        // ¿El parseo fue exitoso?
        public bool Exitoso { get; set; }

        // Mensaje para mostrar al usuario (éxito o descripción del error)
        public string Mensaje { get; set; }

        // El árbol construido (null si hubo error)
        public ArbolExpresion Arbol { get; set; }

        // Constructor base
        public ResultadoParseo()
        {
            Exitoso = false;
            Mensaje = "";
            Arbol   = null;
        }

        // Método de utilidad: crea un resultado exitoso
        public static ResultadoParseo Exito(ArbolExpresion arbol)
        {
            return new ResultadoParseo
            {
                Exitoso = true,
                Mensaje = "Expresión válida y parseada correctamente.",
                Arbol   = arbol
            };
        }

        // Método de utilidad: crea un resultado de error
        public static ResultadoParseo Error(string descripcion)
        {
            return new ResultadoParseo
            {
                Exitoso = false,
                Mensaje = "Error: " + descripcion,
                Arbol   = null
            };
        }
    }
}
