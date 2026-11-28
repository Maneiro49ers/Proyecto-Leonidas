# Especificación Técnica de Arquitectura y Prompt para Claude: Proyecto 1 - Ciberinteligencia 2026 (C# Windows Forms)

Este documento contiene la especificación técnica exhaustiva y las instrucciones paso a paso para guiar a un asistente de programación IA (como Claude) en la implementación completa del **Proyecto 1 de Estructuras de Datos III**. Todo el diseño está fundamentado estrictamente en los Tipos de Datos Abstractos (TDA) dinámicos explicados en clase, las restricciones operativas de la materia y el flujo de trabajo por fases de la aplicación.

---

## 1. Visión General del Sistema y Contexto Operativo

### 1.1 Contexto Narrativo
En el año 2026, como analista de ciberinteligencia, se ha interceptado un expediente confidencial filtrado denominado `transmisiones.txt`. El archivo oculta imágenes codificadas, reportes encriptados y una pista de audio global. La transmisión original llegó dividida en tres canales de frecuencia independientes, contaminada con paquetes señuelo (`DESTRUIR`) y alterada por dispositivos perturbadores de señal (*jammers*) que invierten el orden de los datos durante el tránsito (`INVERTIR`).

### 1.2 Objetivo del Sistema
Construir una aplicación de escritorio en **C# con Windows Forms (.NET)** que ejecute el procesamiento y descifrado por fases. El sistema debe clasificar los datos mediante colas por canal, despachar los registros de forma concurrente con un algoritmo Round-Robin hacia dos máquinas compartidas, filtrar o destruir los paquetes basura previa confirmación del usuario, descifrar los contenidos de texto con pilas, y ensamblar el expediente final en un carrusel circular dinámico respaldado por una Bicola con reproducción de audio paralelo.

---

## 2. Restricciones Técnicas y Reglas de Arquitectura

Para asegurar el cumplimiento académico y la correcta evaluación del proyecto, se imponen las siguientes restricciones estrictas:

1. **Lenguaje y Framework**: C# sobre .NET (compatible desde .NET Framework 4.8 hasta .NET 8.0/10.0) utilizando Windows Forms para la interfaz gráfica.
2. **Prohibición Total de Estructuras Preconstruidas**: Queda estrictamente prohibido importar o utilizar las clases del espacio de nombres `System.Collections.Generic` (como `List<T>`, `Stack<T>`, `Queue<T>`, `LinkedList<T>`), de `System.Collections` (`Stack`, `Queue`, `ArrayList`), o de `System.Collections.Concurrent`. Cada TDA debe ser implementado manualmente desde cero en su propio archivo utilizando tipos genéricos (`<T>`).
3. **Prohibición de Paquetes NuGet Externos**: Todo el procesamiento (decodificación Base64, manipulación de imágenes, renderizado de formularios y reproducción de audio) debe realizarse utilizando únicamente las bibliotecas nativas del Framework (`System`, `System.IO`, `System.Drawing`, `System.Windows.Forms`, `System.Media`).
4. **Modularidad en Archivos Independientes**: Cada estructura de datos y clase de modelo debe residir en su propio archivo fuente `.cs`:
   - `Nodo.cs`
   - `Bicola.cs`
   - `PilaConBicola.cs`
   - `ColaConBicola.cs`
   - `Registro.cs`
   - `Pagina.cs`
5. **Pantalla de Portada Obligatoria**: Al iniciar la aplicación, debe desplegarse una vista inicial de portada que identifique formalmente a los estudiantes integrantes del equipo (Nombre, Apellido y Cédula) antes de permitir el acceso al panel de control de las fases.

---

## 3. Especificación Detallada de los Tipos de Datos Abstractos (TDAs)

Las clases de estructuras de datos deben implementarse siguiendo el concepto de **composición**, donde las pilas y colas reutilizan internamente una `Bicola<T>` como atributo privado.

### 3.1 Clase `Nodo<T>` (`Nodo.cs`)
Representa la unidad básica de almacenamiento dinámico doblemente enlazado en el *Heap*.

* **Atributos Públicos**:
  - `Dato`: Elemento genérico de tipo `T`.
  - `Siguiente`: Puntero al nodo posterior (`Nodo<T>`).
  - `Anterior`: Puntero al nodo previo (`Nodo<T>`).
* **Constructores y Métodos**:
  - `Nodo(T valor)`: Inicializa `Dato = valor`, `Siguiente = null` y `Anterior = null`.
  - `Destruir()` / `Limpiar()`: Desvincula las referencias asignando `null` a sus atributos para apoyar la recolección de basura.

### 3.2 Clase `Bicola<T>` (`Bicola.cs`)
Estructura dinámica de doble extremo que combina comportamientos FIFO y LIFO mediante una lista doblemente enlazada.

* **Atributos Privados**:
  - `Frente`: Referencia al primer nodo (`Nodo<T>`).
  - `Final`: Referencia al último nodo (`Nodo<T>`).
  - `Contador`: Entero que rastrea la cantidad exacta de elementos activos.
* **Interfaz de Métodos Públicos**:
  - `Bicola()`: Constructor que establece `Frente = null`, `Final = null` y `Contador = 0`.
  - `bool Vacia()`: Devuelve `true` si `Contador == 0` o `Frente == null`.
  - `int Tamaño()` / `int Cantidad`: Propiedad o método que retorna la variable `Contador`.
  - `bool InsertarFrente(T nuevoItem)`: Agrega un nuevo nodo en la cabeza de la lista y actualiza los punteros `Siguiente` y `Anterior`.
  - `bool InsertarFinal(T nuevoItem)`: Agrega un nuevo nodo al final de la lista.
  - `T ExtraerFrente()`: Remueve y retorna el elemento en la cabeza de la bicola. Si está vacía, retorna `default(T)`.
  - `T ExtraerFinal()`: Remueve y retorna el elemento en la cola de la bicola. Si está vacía, retorna `default(T)`.
  - `T VerFrente()`: Consulta y retorna el elemento en la cabeza sin removerlo (operación de sondeo).
  - `T VerFinal()`: Consulta y retorna el elemento en el fondo sin removerlo (operación de sondeo).
  - `T[] ObtenerElementos()`: Método de recorrido auxiliar que permite iterar o copiar los elementos a un arreglo de visualización para la GUI sin alterar ni vaciar la estructura interna.

### 3.3 Clase `PilaConBicola<T>` (`PilaConBicola.cs`)
Implementación de la estructura LIFO (*Last In, First Out*) por composición encapsulando una `Bicola<T>`.

* **Atributo Privado**:
  - `bicola`: Instancia interna de tipo `Bicola<T>`.
* **Interfaz de Métodos Públicos**:
  - `PilaConBicola()`: Constructor que instancia `bicola = new Bicola<T>()`.
  - `void Apilar(T item)`: Llama internamente a `bicola.InsertarFrente(item)`.
  - `T Desapilar()`: Llama internamente a `bicola.ExtraerFrente()`.
  - `T Tope()` / `Cima()`: Llama internamente a `bicola.VerFrente()`.
  - `bool Vacia()`: Llama internamente a `bicola.Vacia()`.
  - `int Cantidad()`: Llama internamente a `bicola.Tamaño()`.

### 3.4 Clase `ColaConBicola<T>` (`ColaConBicola.cs`)
Implementación de la estructura FIFO (*First In, First Out*) por composición encapsulando una `Bicola<T>`.

* **Atributo Privado**:
  - `bicola`: Instancia interna de tipo `Bicola<T>`.
* **Interfaz de Métodos Públicos**:
  - `ColaConBicola()`: Constructor que instancia `bicola = new Bicola<T>()`.
  - `void Encolar(T item)`: Llama internamente a `bicola.InsertarFinal(item)`.
  - `T Desencolar()`: Llama internamente a `bicola.ExtraerFrente()`.
  - `T Frente()`: Llama internamente a `bicola.VerFrente()`.
  - `T Fondo()`: Llama internamente a `bicola.VerFinal()`.
  - `bool Vacia()`: Llama internamente a `bicola.Vacia()`.
  - `int Cantidad()`: Llama internamente a `bicola.Tamaño()`.

### 3.5 Clase `Registro` (`Registro.cs`)
TDA que modela la trama codificada leída de cada línea del archivo de transmisión.

* **Propiedades Públicas**:
  - `Id` (`int`): Identificador único extraído del delimitador `()`.
  - `Canal` (`int`): Identificador del canal asignado (valores 1, 2 o 3) extraído de `[]`.
  - `Operacion` (`string`): Tipo de contenido (`AUDIO`, `IMAGEN`, `TEXTO`, `DESTRUIR`, `INVERTIR`) extraído de `<>`.
  - `Payload` (`string`): Cadena de datos codificada extraída de `{}`.
* **Constructor**: `Registro(int id, int canal, string operacion, string payload)`.

### 3.6 Clase `Pagina` (`Pagina.cs`)
TDA que representa una diapositiva o elemento visual dentro del carrusel confidencial.

* **Propiedades Públicas**:
  - `Numero` (`int`): Número secuencial de página (1, 2, 3...).
  - `Imagen` (`System.Drawing.Image?`): Objeto de imagen Bitmap decodificado o heredado de la variable de estado.
  - `Descripcion` (`string`): Texto plano descifrado correspondiente a la página.
* **Constructor**: `Pagina(int numero, Image? imagen, string descripcion)`.

---

## 4. Pipeline del Proyecto: Fases de Procesamiento

El pipeline del proyecto se compone de seis fases secuenciales interactivas. Cada fase se activa mediante un botón en la interfaz gráfica y actualiza los controles visuales correspondientes.

### 4.1 Fase 1: Lectura de Archivo (`FileReader`)
* **Función**: Carga la ruta del archivo `transmisiones.txt` mediante un `OpenFileDialog` o desde la ruta del proyecto.
* **Regla de Interfaz Gráfica**: Para evitar el congelamiento de la GUI debido a líneas que contienen cadenas Base64 de varios megabytes, no se debe volcar el texto crudo en un `TextBox` convencional. Se debe recorrer el archivo y poblar un `ListBox` o `TextBox` formateado donde cada línea extensa se trunca a una vista previa de 40 a 80 caracteres indicando su longitud total entre corchetes (ej. `(101)[1]<IMAGEN>{iVBORw0KGgoAAAANSUhEUgAA...} [Longitud: 2,450,120 chars]`).

### 4.2 Fase 2: Extractor con Pila y Clasificador por Canales (`ChannelEnqueuer`)
* **Algoritmo de Extracción**: Recorre el archivo línea por línea y carácter por carácter. Utiliza una instancia de `PilaConBicola<char>` para el control de contexto de delimitadores y un `StringBuilder` para acumular el contenido de cada campo:
  1. Al encontrar un símbolo de apertura (`(`, `[`, `<`, `{`), lo apila en `PilaConBicola<char>` y reinicia el `StringBuilder`.
  2. Mientras la pila no esté vacía, acumula los caracteres leídos en el `StringBuilder`.
  3. Al detectar el símbolo de cierre correspondiente (`)`, `]`, `>`, `}`), desapila el símbolo de apertura y asigna la cadena acumulada al campo respectivo del objeto `Registro`:
     - `()` $\rightarrow$ `Id` (convertido a `int`).
     - `[]` $\rightarrow$ `Canal` (convertido a `int`).
     - `<>` $\rightarrow$ `Operacion` (`string`).
     - `{}` $\rightarrow$ `Payload` (`string`).
* **Asignación a Colas**: Una vez instanciado el `Registro`, se verifica su propiedad `Canal` y se encola inmediatamente en su correspondiente cola de canal (`canal1`, `canal2` o `canal3`), las cuales son tres instancias independientes de `ColaConBicola<Registro>`.
* **Visualización**: Se despliegan en pantalla tres listas visuales que representan las colas de cada canal sin alterar su contenido interno.

### 4.3 Fase 3: Despachador Round-Robin y Manejo de Jammer (`RoundRobinSimulator`)
* **Simulación Concurrente**: Simula el procesamiento de los 3 canales de frecuencia sobre las 2 máquinas compartidas.
* **Bucle Round-Robin**: Ejecuta un ciclo `while` mientras al menos uno de los tres canales contenga elementos. En cada vuelta, desencola **exactamente un registro por canal en turno estricto (1 $\rightarrow$ 2 $\rightarrow$ 3 $\rightarrow$ 1 $\rightarrow$ 2 $\rightarrow$ 3...)**:
  - Si un canal se vacía antes que los demás, en su turno correspondiente se omite la extracción y se pasa de inmediato al siguiente canal activo.
  - Está strictly prohibido vaciar un canal completo de forma continua antes de pasar al siguiente.
* **Lógica de Destino por Operación**:
  - Si `Operacion` es `AUDIO`, `IMAGEN` o `TEXTO`: Se encola en `colaGuardado` (`ColaConBicola<Registro>`).
  - Si `Operacion` es `DESTRUIR`: Se encola en `colaEliminados` (`ColaConBicola<Registro>`).
  - Si `Operacion` es `INVERTIR` (Jammer): Interrumpe la secuencia para invertir el lote actual acumulado en `colaGuardado`. El procedimiento consiste en:
    1. Desencolar todos los elementos de `colaGuardado` y apilarlos uno a uno en una `PilaConBicola<Registro>` auxiliar.
    2. Desapilar todos los elementos de la `PilaConBicola<Registro>` y re-encolarlos de nuevo en `colaGuardado`.
    3. Descartar definitivamente el registro `INVERTIR`.
* **Visualización**: Muestra el contenido final en pantalla de `colaGuardado` y `colaEliminados`.

### 4.4 Fase 4: Reporte y Confirmación de Eliminados (`Destroyer`)
* **Visualización Previa**: Muestra en una tabla o lista todos los paquetes capturados en `colaEliminados`.
* **Confirmación Obligatoria**: La destrucción de datos no debe ser automática. Debe lanzarse un cuadro de diálogo de confirmación (`MessageBox.Show` con botones Sí/No).
* **Ejecución**: Si el usuario confirma, se vacía la `colaEliminados` mediante desencolados sucesivos y se emite un reporte en pantalla indicando la cantidad total de paquetes señuelo destruidos y sus ID asociados.

### 4.5 Fase 5: Construcción de Historias y Estado Vigente (`StoryBuilder`)
* **Recorrido Unificado**: Recorre la `colaGuardado` en un único ciclo `while (!colaGuardado.EstaVacia())`.
* **Variables de Estado Vigente**: Se mantienen dos variables durante todo el recorrido:
  - `Image? imagenActual = null`
  - `string audioBase64 = ""`
* **Procesamiento de Registros**:
  - **`AUDIO`**: Asigna `audioBase64 = registro.Payload`. **No crea una instancia de `Pagina`**.
  - **`IMAGEN`**: Decodifica la cadena Base64 a un objeto de imagen Bitmap:
    ```csharp
    byte[] imageBytes = Convert.FromBase64String(registro.Payload);
    using (MemoryStream ms = new MemoryStream(imageBytes)) {
        imagenActual = new Bitmap(Image.FromStream(ms));
    }
    ```
    Actualiza `imagenActual`. **No crea una instancia de `Pagina`**.
  - **`TEXTO`**: Contiene el mensaje encriptado por inversión de caracteres. Para descifrarlo:
    1. Apila cada carácter del `Payload` en una `PilaConBicola<char>`.
    2. Desapila caracter por caracter utilizando un `StringBuilder` para reconstruir la cadena en orden correcto.
    3. Instancia una nueva página: `Pagina nuevaPag = new Pagina(numeroPagina++, imagenActual, textoDescifrado)`.
    4. Inserta la página en la estructura del carrusel: `bicolaPaginas.InsertarFinal(nuevaPag)`.
* **Regla Clave**: Solamente los registros de tipo `TEXTO` generan e insertan objetos `Pagina` en `bicolaPaginas`. Los registros de `IMAGEN` únicamente actualizan el estado de `imagenActual` para que las páginas subsiguientes adopten dicha ilustración hasta que aparezca una nueva imagen.

### 4.6 Fase 6: Carrusel Circular Dinámico y Audio en Paralelo (`Carousel`)
* **Entradas**: Recibe la estructura `bicolaPaginas` (`Bicola<Pagina>`) y el string `audioBase64`.
* **Visualización Activa**: La pantalla muestra siempre el elemento devuelto por `bicolaPaginas.VerFrente()`: un control `PictureBox` en la parte superior para `pagina.Imagen` y un `Label` / `TextBox` en la parte inferior para `pagina.Descripcion` y `pagina.Numero`.
* **Rotación Circular sin Listas ni Índices**: El efecto de carrusel infinito se logra manipulando directamente la `Bicola<Pagina>`:
  - **Boton "Siguiente >" o Tecla Derecha ($\rightarrow$)**:
    1. `Pagina actual = bicolaPaginas.ExtraerFrente()`
    2. `bicolaPaginas.InsertarFinal(actual)`
    3. Renderizar `bicolaPaginas.VerFrente()`
  - **Boton "< Anterior" o Tecla Izquierda ($\leftarrow$)**:
    1. `Pagina ultimo = bicolaPaginas.ExtraerFinal()`
    2. `bicolaPaginas.InsertarFrente(ultimo)`
    3. Renderizar `bicolaPaginas.VerFrente()`
* **Navegación por Teclado**: Se debe configurar la propiedad `KeyPreview = true` en el formulario para capturar los eventos `KeyDown` de las flechas direccionales (`Keys.Left` y `Keys.Right`).
* **Reproducción de Audio en Paralelo**:
  - Decodifica `audioBase64` a un archivo temporal `.wav` o a un `MemoryStream`.
  - Inicia la reproducción en bucle continuo utilizando la clase nativa `System.Media.SoundPlayer`:
    ```csharp
    SoundPlayer player = new SoundPlayer(audioStream);
    player.PlayLooping();
    ```
  - **Control de Liberación**: En el evento `FormClosing` del formulario, se debe detener obligatoriamente el reproductor (`player.Stop()`) y liberar los recursos para evitar bloqueos del sistema de sonido.

---

## 5. Diseño de Interfaz Gráfica de Usuario (GUI)

La interfaz en Windows Forms debe organizarse mediante un control principal de pestañas (`TabControl`) o un panel navegable con los siguientes elementos:

1. **Pantalla 0: Portada**
   - Título destacado: "Proyecto 1 - Estructura de Datos III".
   - Panel de datos de los integrantes: Nombres, Apellidos, Cédulas y Sección.
   - Botón: "Iniciar Sistema de Ciberinteligencia".
2. **Pantalla 1: Fases 1 y 2 (Carga y Clasificación)**
   - Botón "Cargar transmisiones.txt".
   - `ListBox` para vista previa truncada del archivo crudo.
   - Botón "Procesar y Clasificar Canales".
   - Tres controles `ListBox` o `ListView` para mostrar `Canal 1`, `Canal 2` y `Canal 3`.
3. **Pantalla 2: Fases 3 y 4 (Round-Robin y Limpieza)**
   - Botón "Ejecutar Despacho Round-Robin".
   - `ListBox` para `ColaGuardado` y `ListBox` para `ColaEliminados`.
   - Botón "Destruir Paquetes Seleccionados / Confirmar Destrucción".
4. **Pantalla 3: Fases 5 y 6 (Carrusel y Reproducción)**
   - Botón "Ensamblar Expediente Confidencial".
   - `PictureBox` (modo de estiramiento `Zoom` o `CenterImage`).
   - `Label` para número de página y `TextBox` multilínea de solo lectura para el texto descifrado.
   - Botones navegables: `<< Anterior` y `Siguiente >>`.
   - Indicador de estado de audio ("Reproduciendo audio de fondo en bucle...").

---

## 6. Prompt Máster para la Generación Completa de Código en Claude

A continuación se presenta el prompt optimizado que el estudiante debe copiar y entregar a Claude para obtener el código fuente completo, listo para compilar.

```text
PROMPT PARA CLAUDE:

Actúa como un Arquitecto de Software Senior y Docente de Estructuras de Datos en C#. Necesito que implementes la solución completa para el "Proyecto 1 - Ciberinteligencia 2026" en C# con Windows Forms (.NET).

RESTRICCIONES OBLIGATORIAS:
1. NO utilices ninguna estructura de datos preconstruida del framework (prohibido System.Collections.Generic.List, Stack, Queue, LinkedList, etc.).
2. NO utilices ningún paquete NuGet externo. Utiliza únicamente las librerías nativas del sistema (System, System.IO, System.Drawing, System.Windows.Forms, System.Media).
3. Implementa de forma explícita cada TDA en su propio archivo fuente independiente utilizando Generic Types (<T>):
   - Nodo.cs
   - Bicola.cs (Lista doblemente enlazada con Frente, Final, Contador, InsertarFrente, InsertarFinal, ExtraerFrente, ExtraerFinal, VerFrente, VerFinal, Vacia, Tamaño y ObtenerElementos).
   - PilaConBicola.cs (Implementada por COMPOSICIÓN encapsulando una Bicola<T> privada).
   - ColaConBicola.cs (Implementada por COMPOSICIÓN encapsulando una Bicola<T> privada).
   - Registro.cs (Modelando Id, Canal, Operacion, Payload).
   - Pagina.cs (Modelando Numero, Imagen, Descripcion).

FLUJO Y FASES A IMPLEMENTAR EN EL FORMULARIO PRINCIPAL (Form1.cs):
- Portada Inicial: Con datos del equipo (Nombre, Apellido, Cédula).
- Fase 1: FileReader con truncado de líneas Base64 extensas en la vista previa del ListBox.
- Fase 2: Extractor de delimitadores (), [], <>, {} usando PilaConBicola<char> + StringBuilder y encolado inmediato en 3 colas de canal (ColaConBicola<Registro>).
- Fase 3: Despachador Round-Robin turno a turno (1->2->3) hacia colaGuardado y colaEliminados. Ante la operación <INVERTIR>, debe invertir el lote acumulado en colaGuardado desencolando a una PilaConBicola<Registro> y re-encolando.
- Fase 4: Confirmación por MessageBox antes de vaciar colaEliminados y emitir el reporte de destrucción.
- Fase 5: StoryBuilder en un único bucle procesando la colaGuardado. Mantiene variables de estado (imagenActual, audioBase64). Solo las operaciones TEXTO descifran su payload invirtiendo caracteres con PilaConBicola<char> e insertan una Pagina en bicolaPaginas.
- Fase 6: Carrusel Circular manipulando directamente la Bicola<Pagina> (Siguiente: ExtraerFrente -> InsertarFinal; Anterior: ExtraerFinal -> InsertarFrente). Soporte de navegación por teclado (flechas Izquierda/Derecha) y reproducción de audio en bucle continuo con System.Media.SoundPlayer, deteniendo el sonido en el evento FormClosing.

Por favor, genera el código fuente completo, limpio, bien comentado y separado bloque por bloque con los nombres exactos de cada archivo .cs.
```
