# AGENTS.md — Guía para trabajar en este repo

Léela **entera antes de empezar cualquier tarea**. Vale para personas y para asistentes de IA
(Claude Code la importa desde `CLAUDE.md`).

## Qué es esto

**Proyecto 1 de Estructuras de Datos III — Ciberinteligencia 2026.** App de escritorio en C# /
Windows Forms (.NET 10) que procesa `transmisiones.txt` en 6 fases usando **solo TDA propios**
(Bicola, Pila y Cola por composición). Fuente oficial: la página del proyecto (https://diegotineo.github.io/P1D3/, carga con JavaScript: ábrela en un navegador). Copia local, **más antigua y con algunos nombres distintos**: [`docs/especificacion-proyecto1-csharp.md`](./docs/especificacion-proyecto1-csharp.md). Si difieren, manda la página.

## Reglas de trabajo (obligatorias)

1. **Paso a paso.** Un TDA o una fase a la vez, compilada y probada antes de pasar a la siguiente.
2. **Restricciones académicas, sin excepciones:** nada de `System.Collections.*`, LINQ ni NuGet.
   El build lo verifica; **nunca** saltarlo con `-p:SaltarVerificacion=true` para entregar.
3. **Nombres exactos de la página oficial** para TDA, modelos y métodos: `EliminarFrente/EliminarFinal`, `EstaVacia()`, `Cantidad` (propiedad), `Recorrer()`, `VerTope()`, `VerFrente()`…
4. **No fingir.** Una fase sin implementar se ve como pendiente, no con datos inventados.
5. **Commits y push solo cuando se piden.**
6. **Idioma:** español en código, UI, comentarios, commits y comunicación.

## Receta de lectura por tarea

1. **¿Dónde va esto?** → [`MAP.md`](./MAP.md): fase → carpeta → sección de la spec.
2. **¿Qué exige la spec?** → solo la sección que indique el MAP (§3.x para TDA, §4.x para fases).
3. **¿Cómo encaja?** → el `README.md` del módulo o de la carpeta de `Compartido/`.
4. Estructura y reglas de dependencia → [`ARQUITECTURA.md`](./ARQUITECTURA.md).

No leas: `bin/`, `obj/`, ni módulos vecinos (no se importan entre sí).

## Patrones del código

| Necesidad | Cómo se hace aquí |
|-----------|-------------------|
| Guardar datos en memoria | `Bicola<T>`, `PilaConBicola<T>`, `ColaConBicola<T>` de `Compartido/Estructuras`; arreglos `T[]` solo para pasar datos a la GUI |
| Lógica de una fase | Clase en `Modulos/<X>/Servicios/`, sin `System.Windows.Forms`, para probarla desde consola |
| Pantalla de una fase | `UserControl` en `Modulos/<X>/Componentes/`; solo llama al servicio y muestra |
| Datos entre fases | Los pasa `Aplicacion/FormPrincipal`; un módulo nunca llama a otro |
| Confirmaciones | `MessageBox.Show(..., MessageBoxButtons.YesNo)` en la pantalla, nunca en el servicio |
| Colores y fuentes | `Compartido/UI/Tema` («atardecer neón»: rosa, naranja, amarillo, cian, morado sobre violeta oscuro; Impact para titulares y Bahnschrift para texto, ambas ya instaladas en Windows). Nunca un `Color.FromArgb` ni un `new Font` suelto en una pantalla |
| Botones, listas y tarjetas | `Controles.Boton / Lista / ListaConTitulo` de `Compartido/UI` (devuelven `BotonNeon`, `ListaHud`, `TarjetaHud`); no usar `Button` ni `ListBox` a pelo. Una lista se llena con `Rellenar(string[])`, no con `Items.Add` |
| Audio en bucle | Expediente (el audio del archivo es **MP3**): `ReproductorMci` de `Compartido/Audio` (`winmm.dll`, como la guía oficial). Música de la portada (WAV propio): `ReproductorBucle` (`SoundPlayer`). Siempre `Detener()` al salir. `OpcionesApp.SinAudio` lo apaga (capturas y pruebas). MCI solo funciona en un hilo STA: en las pruebas usar `HiloSta` |
| Pruebas | Método estático `[Prueba]` en `pruebas/Leonida.Pruebas/<misma ruta que src>`; `Afirmar.Igual/Verdadero/Lanza` |
| Ver la interfaz | `dotnet run --project pruebas/Leonida.Pruebas -- --capturas <carpeta>`: genera PNG de las pantallas con la ventana fuera de la vista, sin audio y sin enviar teclas ni clics |

Cada TDA y cada servicio lleva pruebas del **caso correcto** y de los **bordes** (estructura vacía,
un solo elemento, canal que se vacía antes, `INVERTIR` con `colaGuardado` vacía…).

## Antes de dar por terminada una tarea

```powershell
dotnet build Leonida.slnx
dotnet run --project pruebas/Leonida.Pruebas
dotnet run --project src/Leonida.App
```

1. Build sin errores (incluye el chequeo de restricciones).
2. Todas las pruebas pasan.
3. Si cambió la UI: generar las capturas (`-- --capturas`) y mirarlas, o abrir la app y recorrer la fase a mano.
4. Actualizar el **Estado** en `MAP.md` y el `README.md` del módulo si cambió lo que expone.
