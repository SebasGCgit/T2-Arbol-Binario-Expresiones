================================================================
  SISTEMA DE EXPRESIONES MATEMÁTICAS JERÁRQUICAS
  Estructura de Datos — SIST1201A — Ciclo IV — 2026-1
  Docente: Dr. Eric Gustavo Coronel Castillo
================================================================
  README — BASE INICIAL DEL PROYECTO
  Elaborado por: Integrante 1 (Líder e Integrador)
================================================================

AVISO IMPORTANTE
----------------
Este repositorio contiene SOLO LA BASE del proyecto.
No está completo. Cada integrante debe implementar
la parte que le corresponde según su rol.

El proyecto compila tal como está, pero la mayoría de
funcionalidades muestran un mensaje de "pendiente"
hasta que cada integrante implemente sus métodos TODO.


CÓMO ABRIR EL PROYECTO EN VISUAL STUDIO
-----------------------------------------
1. Clona el repositorio desde GitHub:
      git clone https://github.com/tuusuario/SistemaExpresiones.git

2. Abre Visual Studio 2022.

3. En la pantalla de inicio haz clic en:
      "Abrir un proyecto o solución"

4. Navega hasta la carpeta clonada y selecciona:
      SistemaExpresiones.csproj

5. Visual Studio cargará todos los archivos automáticamente.


CÓMO COMPILAR Y EJECUTAR DESDE VISUAL STUDIO
----------------------------------------------
  Compilar:   Ctrl + Shift + B
  Ejecutar:   F5  (con depurador)
              Ctrl + F5  (sin depurador, recomendado)

Si ves un error sobre el framework, ve a:
  SistemaExpresiones.csproj → cambia net8.0 por net6.0


ESTRUCTURA DEL PROYECTO
-------------------------
SistemaExpresiones/
│
├── Entidades/
│   └── Nodo.cs                ← Integrante 2
│
├── Estructuras/
│   ├── ArbolExpresion.cs      ← Integrante 2  (TODO 1 al 9)
│   └── ListaManual.cs         ← Integrante 2  (ya tiene base)
│
├── Logica/
│   ├── Parser.cs              ← Integrante 3  (TODO A, B, C, D y 1 al 3)
│   └── ResultadoParseo.cs     ← Integrante 3  (ya está completo)
│
├── Interfaz/
│   ├── Consola.cs             ← Integrante 4  (TODO 1 al 6)
│   └── Menu.cs                ← Integrante 4  (TODO en opciones)
│
├── Program.cs                 ← Integrante 1  (no tocar)
├── SistemaExpresiones.csproj  ← Integrante 1  (no tocar)
└── README.txt                 ← Integrante 5  (este archivo)


QUÉ DEBE HACER CADA INTEGRANTE
--------------------------------

Integrante 1 — Líder e Integrador
  - Organiza GitHub (ramas, pull requests, revisiones).
  - Verifica que el proyecto compile al unir los cambios.
  - Coordina que nadie toque archivos de otro integrante.
  - Sube la versión final integrada.
  - Archivos: Program.cs, SistemaExpresiones.csproj, README.txt

Integrante 2 — Árbol Binario
  - Implementa los TODO en ArbolExpresion.cs (TODO 1 al 9):
      TODO 1: ObtenerAltura()
      TODO 2: ContarNodosTotales()
      TODO 3: ContarOperadores()
      TODO 4: ContarOperandos()
      TODO 5: RecorridoPreOrden()
      TODO 6: RecorridoInOrden()
      TODO 7: RecorridoPostOrden()
      TODO 8: Evaluar()
      TODO 9: ObtenerSubexpresiones() (opcional/extra)
  - Puede mejorar ListaManual.cs si lo necesita.
  - Archivos: Entidades/Nodo.cs, Estructuras/ArbolExpresion.cs,
              Estructuras/ListaManual.cs

Integrante 3 — Parser y Validaciones
  - Implementa los TODO en Parser.cs:
      TODO A: Conectar validaciones con el método Parsear()
      TODO B: Validar paréntesis balanceados
      TODO C: Validar caracteres inválidos
      TODO D: Algoritmo principal de parseo (árbol desde infija)
      TODO 1: ValidarParentesis()
      TODO 2: EsOperador()
      TODO 3: ObtenerPrecedencia()
  - Archivos: Logica/Parser.cs, Logica/ResultadoParseo.cs

Integrante 4 — Consola y Funcionalidades
  - Implementa los TODO en Consola.cs:
      TODO 1: EscribirTitulo() con diseño visual
      TODO 2: EscribirError() con color o símbolo
      TODO 3: EscribirExito() con color o símbolo
      TODO 4: EscribirSeparador() decorativo
      TODO 5: LimpiarPantalla()
      TODO 6: Pausa()
  - Completa el menú en Menu.cs:
      - Agrega opciones extra (prefija, postfija, estadísticas)
      - Implementa el historial de expresiones (sin List<T>)
      - Implementa la visualización del árbol
      - Implementa la sección de Ayuda
  - Archivos: Interfaz/Consola.cs, Interfaz/Menu.cs

Integrante 5 — Informe, Pruebas y Exposición
  - Redacta el informe académico en PDF.
  - Realiza pruebas con expresiones válidas e inválidas.
  - Toma capturas de pantalla del sistema funcionando.
  - Graba el video de demostración.
  - Actualiza este README con la información final del grupo.
  - Prepara el guion de exposición.
  - Archivos: README.txt (y documentos externos al proyecto)


REGLA FUNDAMENTAL — SIN COLECCIONES DE .NET
---------------------------------------------
NO está permitido usar:
  List<T>
  Stack<T>
  Queue<T>
  Dictionary<TKey, TValue>
  LinkedList<T>
  ArrayList
  ni ninguna otra colección de System.Collections

Las estructuras auxiliares deben hacerse con NODOS PROPIOS
y punteros Siguiente, igual que en el Examen T1.
NO uses arreglos (arrays) como sustituto de las colecciones.

Ejemplo correcto (como ListaVideojuegos del T1):
  class NodoCadena {
      public string Valor;
      public NodoCadena Siguiente;
  }
  class ListaManual {
      private NodoCadena cabeza;
      // métodos: Agregar, Obtener, Limpiar...
  }

La clase ListaManual.cs ya sigue este patrón exacto.
Si necesitas una Pila o Cola, créala igual: con nodos propios
y un puntero cima/frente. Puedes agregarlas en Estructuras/
(por ejemplo: PilaManual.cs, ColaManual.cs).


FLUJO DE TRABAJO EN GITHUB
----------------------------
1. El líder (Integrante 1) crea el repositorio y sube esta base.
2. Cada integrante crea su propia rama:
     git checkout -b rama-integrante2
     git checkout -b rama-integrante3
     git checkout -b rama-integrante4
3. Cada uno trabaja solo en sus archivos.
4. Cuando terminan, hacen Pull Request a la rama principal.
5. El líder revisa, resuelve conflictos y aprueba el merge.
6. La rama main siempre debe compilar correctamente.


EXPRESIONES DE EJEMPLO PARA PROBAR
------------------------------------
Simples:
  5 + 3
  10 - 4
  3 * 4
  15 / 3

Intermedias:
  (5 + 3) * 2
  10 / (2 + 3)
  2 ^ 8

Complejas:
  ((8 - 2) * 3) + 5
  ((5 + 3) * 2) - (8 / (4 - 2))

Inválidas (para probar manejo de errores):
  (vacío)
  5 + * 3
  (5 + 3
  5 % 3

================================================================
  Universidad Privada del Norte — Ingeniería de Sistemas
  Semestre 2026-1
================================================================
