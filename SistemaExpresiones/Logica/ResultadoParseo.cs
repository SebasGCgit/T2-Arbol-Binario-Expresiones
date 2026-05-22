using SistemaExpresiones.Estructuras;

namespace SistemaExpresiones.Logica
{
    public class ResultadoParseo
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }
        public ArbolExpresion Arbol { get; set; }

        // Inicializa un resultado vacío.
        public ResultadoParseo()
        {
            Exitoso = false;
            Mensaje = "";
            Arbol = null;
        }

        // Crea un resultado exitoso.
        public static ResultadoParseo Exito(ArbolExpresion arbol)
        {
            return new ResultadoParseo
            {
                Exitoso = true,
                Mensaje = "Expresión válida y parseada correctamente.",
                Arbol = arbol
            };
        }

        // Crea un resultado con error.
        public static ResultadoParseo Error(string descripcion)
        {
            return new ResultadoParseo
            {
                Exitoso = false,
                Mensaje = descripcion,
                Arbol = null
            };
        }
    }
}
