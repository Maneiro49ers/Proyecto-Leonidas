# Recepcion — Fases 1 y 2: lectura del archivo y clasificación por canales

**Spec:** `docs/especificacion-proyecto1-csharp.md` §4.1 (FileReader) y §4.2 (ChannelEnqueuer) · GUI §5 Pantalla 1

## Expone
- `PantallaRecepcion` (Componentes/) — eventos `ClasificacionTerminada(ResultadoClasificacion)` y `ClasificacionInvalidada` (otro archivo cargado).
- `LectorArchivo` (Servicios/) — Fase 1: `FileReader(ruta) → string` (`File.ReadAllText`); `Lineas(contenido)` para la vista previa; `CarpetaDatos()`.
- `ClasificadorCanales` (Servicios/) — Fase 2: `ChannelEnqueuer(contenido)` → `ResultadoClasificacion` (canal1, canal2, canal3); `Extraer(linea, out error)`.
- `ResultadoClasificacion` (Modelos/) — `Canal1/2/3` (`ColaConBicola<Registro>`) y `Errores`.
- Vista previa truncada: `Compartido/Utils/TextoVistaPrevia.Linea` (60 chars + `...} [Longitud: N chars]` si pasa de 80).

## Notas
- Nunca volcar el texto crudo a un `TextBox`: las líneas Base64 pesan megabytes y congelan la GUI.
- Las vistas usan `Recorrer()`: las colas llegan intactas a la Fase 3.
- Dentro de un campo solo cuentan su apertura y cierre (un TEXTO puede traer `(` o `:)`).
  El `{}` Payload es el último campo y lo cierra **la última `}` de la línea** (un texto invertido trae `}…{`).
- Líneas mal formadas (campo faltante/repetido, canal ≠ 1–3, operación desconocida) se descartan y se avisan; no detienen el proceso.
