# Expediente — Fases 5 y 6: ensamblado de páginas, carrusel circular y audio

**Spec:** `docs/especificacion-proyecto1-csharp.md` §4.5 (StoryBuilder) y §4.6 (Carousel) · GUI §5 Pantalla 3

## Expone
- `PantallaExpediente` (Componentes/) — `RecibirGuardado(cola)`, `Reiniciar()`, `DetenerAudio()` y `Navegar(Keys)`.
- `Pagina` (Modelos/) — `Numero`, `Imagen`, `Descripcion`.
- `ConstructorHistorias` (Servicios/) — Fase 5: `StoryBuilder(colaGuardado)` → `ResultadoExpediente` (Paginas, AudioBase64, Advertencias). **Consume** la cola. Libera con `Dispose` las imágenes que ninguna página usó. También `Descifrar` y `DecodificarImagen`.
- `PantallaExpediente.Carousel(bicolaPaginas, audioBase64)` — Fase 6 con la firma de la página; `LiberarImagenes()` hace `Dispose` de los Bitmaps (FormClosing y al rearmar).
- `Carrusel` (Servicios/) — rotación de la Fase 6: `Actual` = `VerFrente()`; `Siguiente()` = EliminarFrente→InsertarFinal; `Anterior()` = EliminarFinal→InsertarFrente.
- `ReproductorAudio` (Servicios/) — `Decodificar(base64, out extension)` reconoce MP3 o WAV por su cabecera; `Iniciar/Detener` usan `ReproductorMci` (`winmm.dll`, `play ... repeat`, como la guía oficial). `Pausar/Reanudar` suspende y continúa el audio sin cerrarlo. `Detener()` cierra el audio y borra el archivo temporal.

## Notas
- Solo `TEXTO` crea páginas. `IMAGEN` y `AUDIO` solo actualizan el estado vigente; si hay varios AUDIO gana el último.
- Una IMAGEN con Base64 inválido no detiene nada: se avisa y se conserva la imagen anterior.
- Teclado: `FormPrincipal` tiene `KeyPreview = true` y navega en `KeyDown`. Como las flechas sobre un botón
  nunca llegan a `KeyDown`, `ProcessCmdKey` las reenvía a ese mismo manejador cuando esta pestaña está visible.
- El audio se detiene en `FormClosing` y también al cargar o clasificar otro archivo.
- El botón «Pausar música» alterna con «Reanudar música» y conserva el recurso abierto sin reiniciar el MP3/WAV.
