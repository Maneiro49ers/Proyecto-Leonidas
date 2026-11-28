# Portada — Pantalla 0: identificación del equipo

**Spec:** `docs/especificacion-proyecto1-csharp.md` §2 restricción 5 · GUI §5 Pantalla 0

## Expone
- `PantallaPortada` (Componentes/) — eventos `IniciarSolicitado`; métodos `DetenerMusica()` y `ReanudarMusica()` (no suena si el usuario la silenció). Tarjeta del equipo, botón «Iniciar Sistema de Ciberinteligencia» y botón «Música: sí/no».
- `EscenaPortada` (Componentes/) — fondo ilustrado dibujado por código (cielo, sol con franjas, ciudad, palmeras, rejilla, título) en un bitmap en caché; apila sus hijos abajo y al centro.
- `DatosEquipo` (Modelos/) — sección e integrantes (Nombre, Apellido, Cédula). **Completar con los datos reales.**
- `SintetizadorSynthwave` y `MusicaPortada` (Servicios/) — música original generada por código (Am–F–C–G, 92 BPM, ≈ 21 s) que suena en bucle hasta pulsar «Iniciar» o cerrar la ventana.

## Notas
- Sin imágenes, fuentes ni audios externos. La música se genera al abrir la app (≈ 0,1 s) y se puede silenciar con el botón.
- `OpcionesApp.SinAudio` (o la variable de entorno `LEONIDA_SIN_AUDIO=1`) la desactiva.
