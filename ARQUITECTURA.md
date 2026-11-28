# Arquitectura — Ciberinteligencia 2026 (Proyecto 1 · Estructuras de Datos III)

Aplicación de escritorio **C# / Windows Forms (.NET 10)** organizada por **dominios**, con la misma
lógica que Tuobra.app: un shell que compone, módulos autocontenidos por dominio y una capa compartida.
La especificación funcional completa está en [`docs/especificacion-proyecto1-csharp.md`](./docs/especificacion-proyecto1-csharp.md).

## Stack y restricciones

| Tema | Decisión |
|------|----------|
| Lenguaje / UI | C# (última versión) · Windows Forms · `net10.0-windows` |
| Colecciones | **Prohibido** `System.Collections.*` y LINQ: solo los TDA de `Compartido/Estructuras` |
| Dependencias | **Sin NuGet**: solo `System`, `System.IO`, `System.Text`, `System.Drawing`, `System.Windows.Forms`, `System.Media` y `winmm.dll` (librería nativa de Windows, vía P/Invoke, para el MP3 del carrusel) |
| Usings implícitos | Apagados en `Directory.Build.props` (traerían `System.Collections.Generic` y `System.Linq`) |
| Pruebas | Consola propia en `pruebas/Leonida.Pruebas` (sin xUnit/NUnit, que son NuGet) |

El build **falla** si se rompe una restricción: `Directory.Build.targets` ejecuta
[`scripts/verificar-restricciones.ps1`](./scripts/verificar-restricciones.ps1) antes de compilar cada proyecto.

| Código | Qué detecta |
|--------|-------------|
| LEO001–003 | `System.Collections`, `List<>`, `Stack<>`, `Queue<>`, `IEnumerable<>`, `ArrayList`… |
| LEO004 | LINQ (`System.Linq`, `.ToList()`, `.Where(`…) |
| LEO005 | `<PackageReference>` (NuGet) en un `.csproj` |
| LEO006 | Un módulo que usa otro módulo |
| LEO007 | `Compartido/` que usa un módulo |

## Estructura

```
Proyecto Leonida/
├── AGENTS.md · ARQUITECTURA.md · MAP.md · CLAUDE.md · README.md
├── Directory.Build.props / .targets   # config común + chequeo de restricciones
├── Leonida.slnx
├── docs/                              # especificación
├── datos/                             # transmisiones.txt (entrada de la Fase 1)
├── scripts/                           # verificar-restricciones.ps1
├── src/Leonida.App/
│   ├── Program.cs
│   ├── Aplicacion/                    # Shell: FormPrincipal (Portada → pestañas de fases),
│   │                                  #   orquesta el paso de datos entre fases; EncabezadoApp (franja del título)
│   ├── Modulos/
│   │   ├── Portada/                   # Pantalla 0
│   │   ├── Recepcion/                 # Fases 1–2
│   │   ├── Despacho/                  # Fases 3–4
│   │   └── Expediente/                # Fases 5–6
│   └── Compartido/
│       ├── Estructuras/               # Nodo, Bicola, PilaConBicola, ColaConBicola
│       ├── Dominio/                   # Registro (lo usan 3 módulos)
│       ├── UI/                        # Tema («atardecer neón»), BotonNeon, ListaHud, TarjetaHud,
│       │                              #   BarraPestanas, Controles (fábrica), Pintura, TemaOscuro
│       ├── Audio/                     # ReproductorMci (MP3/WAV con winmm, carrusel) y ReproductorBucle (WAV con SoundPlayer, portada)
│       └── Utils/                     # Truncado de vista previa, Base64
└── pruebas/Leonida.Pruebas/           # Corredor propio; refleja la estructura de src/
```

## Anatomía de un módulo

```
Modulos/Recepcion/
├── Componentes/   # UserControl de la pantalla (solo UI: botones, listas, MessageBox)
├── Servicios/     # Lógica de la fase, sin Windows Forms → se prueba desde consola
├── Modelos/       # Tipos que solo usa este módulo
└── README.md      # Puntero: qué fase, qué expone, notas que muerden (≤ 25 líneas)
```

## Reglas de dependencia

```
Program ─▶ Aplicacion ─▶ Modulos/* ─▶ Compartido
```

- **Islas:** un módulo no usa otro módulo. Lo que comparten (p. ej. `Registro`) sube a `Compartido/`.
- **El paso de datos entre fases lo hace `Aplicacion/`:** Recepcion entrega las 3 `ColaConBicola<Registro>`,
  el shell se las pasa a Despacho, y así hasta Expediente. Ningún módulo llama a otro.
- **`Compartido/` no conoce a ningún módulo.**
- **Servicios sin UI:** la lógica de cada fase no usa `System.Windows.Forms`; la pantalla solo la llama y muestra.
- Las vistas leen las estructuras con `Recorrer()`: mostrar no debe vaciar ni alterar.

## Convenciones

- Carpetas, clases y textos en **español**; abreviaturas técnicas en inglés (`UI`, `Utils`).
- **Nombres exactos de la página oficial** (https://diegotineo.github.io/P1D3/) para los TDA y modelos (`Nodo.cs`, `Bicola.cs`, `Registro.cs`, `Pagina.cs`…).
- Namespace = ruta de carpeta (`Leonida.App.Modulos.Recepcion.Servicios`). Clases `internal` por defecto.
- Colores y fuentes **solo** desde `Compartido/UI/Tema.cs`; ningún control escribe un color a mano.
- **Estilo visual:** atardecer neón (rosa/naranja/amarillo/cian/morado sobre violeta oscuro), titulares en Impact y texto en
  Bahnschrift. Todo el arte (portada, sol, ciudad, palmeras, rejilla) se dibuja por código y la música de la portada se
  sintetiza por código: no hay imágenes, fuentes ni audios externos, ni nada de terceros que licenciar.
- Los controles propios son hijos de los de WinForms (`BotonNeon : Button`, `ListaHud : ListBox`, `TarjetaHud : Panel`):
  conservan teclado, foco y accesibilidad; solo cambia el dibujo.
- **Navegación:** el encabezado trae «Volver a la portada». El panel de fases se arma una sola vez: al volver y pulsar «Iniciar»
  de nuevo se conserva todo lo procesado. Al salir se detiene el audio del carrusel; al regresar se reanuda.
- Mapeo fase → carpeta → sección de la spec: solo en [`MAP.md`](./MAP.md).
