# MAP — fase → carpeta → spec

Spec oficial: https://diegotineo.github.io/P1D3/ (manda). Copia local más antigua: [`docs/especificacion-proyecto1-csharp.md`](./docs/especificacion-proyecto1-csharp.md). Rutas relativas a `src/Leonida.App/`.

## Fases

| Fase | Función de la página oficial | Carpeta | Dónde está | Spec |
|------|-------------------|---------|------------------|------|
| 0 | Portada | `Modulos/Portada/` | `PantallaPortada`, `DatosEquipo` | §2.5, §5 |
| 1 | `FileReader(ruta) → string` | `Modulos/Recepcion/` | `LectorArchivo.FileReader` | §4.1 |
| 2 | `ChannelEnqueuer(contenido) → (canal1, canal2, canal3)` | `Modulos/Recepcion/` | `ClasificadorCanales.ChannelEnqueuer` | §4.2 |
| 3 | `RoundRobinSimulator(canal1, canal2, canal3) → (colaGuardado, colaEliminados)` | `Modulos/Despacho/` | `DespachadorRoundRobin.RoundRobinSimulator` | §4.3 |
| 4 | `Destroyer(colaEliminados) → string` | `Modulos/Despacho/` | `Destructor.Destroyer` | §4.4 |
| 5 | `StoryBuilder(colaGuardado) → (Bicola<Pagina>, audioBase64)` | `Modulos/Expediente/` | `ConstructorHistorias.StoryBuilder` | §4.5 |
| 6 | `Carousel(bicolaPaginas, audioBase64)` | `Modulos/Expediente/` | `PantallaExpediente.Carousel` (usa `Carrusel` y `ReproductorAudio`) | §4.6 |

## TDA y modelos

| Archivo | Carpeta | Spec |
|---------|---------|------|
| `Nodo.cs` | `Compartido/Estructuras/` | §3.1 |
| `Bicola.cs` | `Compartido/Estructuras/` | §3.2 |
| `PilaConBicola.cs` | `Compartido/Estructuras/` | §3.3 |
| `ColaConBicola.cs` | `Compartido/Estructuras/` | §3.4 |
| `Registro.cs` | `Compartido/Dominio/` | §3.5 |
| `Pagina.cs` | `Modulos/Expediente/Modelos/` | §3.6 |

## Pantallas (GUI §5)

| Pantalla | Pestaña en `FormPrincipal` | UserControl |
|----------|----------------------------|-------------|
| 0 Portada | (antes de las pestañas) | `Modulos/Portada/Componentes/PantallaPortada` |
| 1 Carga y clasificación | Fases 1–2 | `Modulos/Recepcion/Componentes/PantallaRecepcion` |
| 2 Round-Robin y limpieza | Fases 3–4 | `Modulos/Despacho/Componentes/PantallaDespacho` |
| 3 Carrusel y reproducción | Fases 5–6 | `Modulos/Expediente/Componentes/PantallaExpediente` |

## Estado

| Pieza | Estado |
|-------|--------|
| Entorno, solución, chequeo de restricciones, corredor de pruebas | ✅ |
| Shell + Portada | ✅ (faltan los datos reales del equipo) |
| TDA (`Compartido/Estructuras`) | ✅ con pruebas (`pruebas/.../Compartido/Estructuras`) |
| `Registro`, `Operaciones` (`Compartido/Dominio`) | ✅ |
| Fases 1–2 (Recepcion) | ✅ con pruebas; el shell pasa los 3 canales a Despacho |
| Fases 3–4 (Despacho) | ✅ con pruebas; el shell pasa colaGuardado a Expediente |
| Fases 5–6 (Expediente) | ✅ con pruebas; teclado ← → y audio detenido en `FormClosing` |
| Interfaz «atardecer neón» (portada ilustrada, música sintetizada, controles propios) | ✅ capturas: `-- --capturas` |
| Datos reales del equipo en la Portada | ⏳ pendiente |
| Prueba con el `transmisiones.txt` oficial | ✅ `datos/transmisiones.txt`: 19 páginas en orden 1–19, MP3 de 225 s; `pruebas/.../Integracion/PruebasArchivoOficial.cs` |

Pruebas que cruzan módulos (flujo completo con el archivo de ejemplo): `pruebas/Leonida.Pruebas/Integracion/`.
