================================================================
  SISTEMA DE EXPRESIONES MATEMÁTICAS JERÁRQUICAS
  Estructura de Datos — SIST1201A — 4º Ciclo — 2026-1
  Docente: Dr. Eric Gustavo Coronel Castillo
================================================================
  README — VERSIÓN FINAL DEL PROYECTO
================================================================

DESCRIPCIÓN DEL PROYECTO
-------------------------
Este proyecto implementa un sistema de consola en C# para analizar,
validar, representar y evaluar expresiones matemáticas mediante un
Árbol Binario de Expresiones.

El sistema permite ingresar expresiones aritméticas en notación infija,
validarlas sintácticamente, construir su árbol binario, visualizar la
estructura jerárquica, evaluar el resultado, convertir a notación prefija
y postfija, mostrar estadísticas del árbol y registrar un historial de
expresiones ingresadas.

Este proyecto NO utiliza colecciones genéricas de .NET como List<T>,
Stack<T>, Queue<T>, Dictionary<TKey, TValue> ni LinkedList<T>. Las
estructuras auxiliares fueron implementadas manualmente mediante nodos
propios.

REQUISITOS
-----------
- Visual Studio 2022
- C# con .NET 6.0 o superior
- Sistema operativo Windows recomendado

CÓMO ABRIR EL PROYECTO EN VISUAL STUDIO
-----------------------------------------
1. Clonar el repositorio desde GitHub:

      git clone https://github.com/SebasGCgit/T2-Arbol-Binario-Expresiones.git

2. Abrir Visual Studio 2022.

3. Seleccionar:

      Abrir un proyecto o solución

4. Buscar la carpeta del proyecto y abrir:

      SistemaExpresiones.csproj

5. Compilar el proyecto con:

      Ctrl + Shift + B

6. Ejecutar el sistema con:

      Ctrl + F5

Si aparece un error relacionado con el framework, abrir el archivo
SistemaExpresiones.csproj y verificar que el TargetFramework sea compatible
con la versión instalada, por ejemplo:

      net6.0
      net8.0

ESTRUCTURA DEL PROYECTO
-------------------------
SistemaExpresiones/
│
├── Entidades/
│   └── Nodo.cs
│
├── Estructuras/
│   ├── ArbolExpresion.cs
│   └── ListaManual.cs
│
├── Logica/
│   ├── Parser.cs
│   └── ResultadoParseo.cs
│
├── Interfaz/
│   ├── Consola.cs
│   └── Menu.cs
│
├── Program.cs
├── SistemaExpresiones.csproj
└── README.txt

DESCRIPCIÓN DE CLASES
----------------------

Entidades/Nodo.cs
Representa un nodo del árbol binario de expresiones. Cada nodo puede
guardar un número o un operador. Tiene referencia a su hijo izquierdo y
derecho.

Estructuras/ArbolExpresion.cs
Implementa las operaciones principales del árbol:
- Evaluación de la expresión.
- Recorridos PreOrden, InOrden y PostOrden.
- Conversión a notación prefija.
- Conversión a notación postfija.
- Cálculo de altura.
- Conteo de nodos.
- Conteo de operadores y operandos.
- Conteo por tipo de operador.
- Obtención de subexpresiones.
- Visualización indentada del árbol.

Estructuras/ListaManual.cs
Lista enlazada simple implementada manualmente con nodos propios.
Se utiliza para guardar recorridos, historial, pasos de evaluación y
subexpresiones.

Logica/Parser.cs
Analiza expresiones matemáticas en notación infija. Valida errores de
sintaxis y construye el árbol binario de expresiones respetando
precedencia de operadores y paréntesis.

Logica/ResultadoParseo.cs
Representa el resultado del análisis de una expresión. Indica si el
parseo fue exitoso, almacena el mensaje correspondiente y devuelve el
árbol construido si la expresión es válida.

Interfaz/Consola.cs
Centraliza los métodos de salida por consola, como títulos, mensajes de
error, mensajes de éxito, separadores, limpieza de pantalla y lectura de
datos.

Interfaz/Menu.cs
Controla el menú principal del sistema. Permite al usuario ingresar
expresiones, visualizar el árbol, evaluar, convertir notaciones, mostrar
estadísticas, revisar historial y consultar ayuda.

Program.cs
Punto de entrada del sistema. Crea el menú principal y ejecuta la
aplicación.

FUNCIONALIDADES IMPLEMENTADAS
------------------------------
- Ingreso de expresiones matemáticas.
- Validación de expresión vacía.
- Validación de caracteres inválidos.
- Validación de paréntesis desbalanceados.
- Validación de operadores seguidos.
- Validación de expresiones incompletas.
- Construcción del árbol binario de expresiones.
- Visualización textual indentada del árbol.
- Evaluación de expresiones.
- Evaluación paso a paso.
- Conversión de infija a prefija mediante recorrido PreOrden.
- Conversión de infija a postfija mediante recorrido PostOrden.
- Cálculo de altura del árbol.
- Conteo total de nodos.
- Conteo de operadores.
- Conteo de operandos.
- Conteo por tipo de operador.
- Identificación de subexpresiones.
- Historial de expresiones ingresadas.
- Ayuda integrada de sintaxis válida.

OPERADORES SOPORTADOS
----------------------
+   Suma
-   Resta
*   Multiplicación
/   División
^   Potencia

REGLAS DE SINTAXIS
-------------------
- Se permiten números enteros y decimales.
- Se permiten espacios entre números y operadores.
- Se pueden usar paréntesis para agrupar operaciones.
- No se permiten operadores inválidos como %, $, @.
- No se permiten dos operadores seguidos.
- No se permite terminar la expresión con un operador.
- No se permite dejar paréntesis abiertos o cerrarlos incorrectamente.

EJEMPLOS VÁLIDOS
-----------------
5 + 3
10 - 4
3 * 4
15 / 3
(5 + 3) * 2
10 / (2 + 3)
2 ^ 3 + 4
((8 - 2) * 3) + 5
((5 + 3) * 2) - (8 / (4 - 2))

EJEMPLOS INVÁLIDOS
-------------------
5 + * 3
(5 + 3
5 +
5 % 3
()
5(3 + 2)

EJEMPLO DE FUNCIONAMIENTO
--------------------------
Expresión ingresada:

      (5 + 3) * 2

Árbol generado:

      └── *
          ├── +
          │   ├── 5
          │   └── 3
          └── 2

Notación prefija:

      * + 5 3 2

Notación postfija:

      5 3 + 2 *

Resultado:

      16

RESTRICCIONES DEL PROYECTO
---------------------------
No se utilizaron como estructura principal ni auxiliar:

- List<T>
- Stack<T>
- Queue<T>
- Dictionary<TKey, TValue>
- LinkedList<T>
- ArrayList
- Colecciones de System.Collections

Las estructuras necesarias se trabajaron con clases propias, nodos y
referencias manuales.

DISTRIBUCIÓN DE ROLES
----------------------

Integrante 1 — Líder e Integrador
- Organización del repositorio en GitHub.
- Integración de ramas.
- Revisión de compilación.
- Coordinación general del proyecto.

Integrante 2 — Árbol Binario
- Implementación de Nodo.cs.
- Implementación de ArbolExpresion.cs.
- Implementación de ListaManual.cs.
- Recorridos, evaluación, altura, conteos y visualización.

Integrante 3 — Parser y Validaciones
- Implementación del Parser.cs.
- Validación de sintaxis.
- Construcción del árbol desde expresión infija.
- Manejo de errores de entrada.

Integrante 4 — Consola e Interfaz
- Implementación de Consola.cs.
- Implementación de Menu.cs.
- Diseño del menú interactivo.
- Conexión de funcionalidades con el usuario.

Integrante 5 — Informe, Pruebas y Exposición
- Elaboración del informe académico.
- Capturas de pantalla.
- Pruebas válidas e inválidas.
- README.
- Guion de exposición y apoyo para video.

FLUJO DE TRABAJO EN GITHUB
----------------------------
El equipo trabajó con ramas para organizar el desarrollo:

- main: versión final estable.
- develop: versión integrada para pruebas.
- ramas por funcionalidad o integrante: desarrollo individual.

Flujo recomendado:

1. Crear rama desde develop.
2. Implementar cambios.
3. Hacer commit con mensaje claro.
4. Hacer push a GitHub.
5. Crear Pull Request hacia develop.
6. Revisar que compile.
7. Integrar a develop.
8. Cuando todo esté estable, integrar develop hacia main.

COMANDOS ÚTILES
----------------

Ver rama actual:

      git branch

Ver archivos modificados:

      git status

Agregar cambios:

      git add .

Crear commit:

      git commit -m "Mensaje claro del cambio"

Subir cambios:

      git push origin nombre-rama

Actualizar rama local:

      git pull origin nombre-rama

PRUEBAS RECOMENDADAS
----------------------

Pruebas válidas:
- 5 + 3
- (5 + 3) * 2
- 5 + 3 * 2
- 10 / (2 + 3)
- ((5 + 3) * 2) - (8 / (4 - 2))
- 2 ^ 3 + 4

Pruebas inválidas:
- 5 + * 3
- 5 + - * 3
- (5 + 3
- 5 %
- 5 +
- 5 % 2
- ()

OBSERVACIONES
--------------
El sistema implementa un árbol binario de expresiones, no un árbol binario
de búsqueda. Por ello, el árbol no se construye comparando si un valor es
menor o mayor, sino respetando la jerarquía de la expresión matemática.

La raíz del árbol representa la operación principal de la expresión. Los
nodos internos representan operadores y las hojas representan operandos.

================================================================
  Universidad Privada del Norte — Ingeniería de Sistemas
  Semestre 2026-1
================================================================