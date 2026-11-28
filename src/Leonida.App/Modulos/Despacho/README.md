# Despacho — Fases 3 y 4: Round-Robin, jammer y destrucción de señuelos

**Spec:** `docs/especificacion-proyecto1-csharp.md` §4.3 (RoundRobinSimulator) y §4.4 (Destroyer) · GUI §5 Pantalla 2

## Expone
- `PantallaDespacho` (Componentes/) — `RecibirCanales(c1, c2, c3)`, `Reiniciar()` y el evento `DespachoTerminado(colaGuardado)`.
- `DespachadorRoundRobin` (Servicios/) — Fase 3: `RoundRobinSimulator(c1, c2, c3)` → `ResultadoDespacho` (Guardado, Eliminados, Bitacora, Vueltas, Inversiones). **Consume** los canales.
- `Destructor` (Servicios/) — Fase 4: `Destroyer(colaEliminados) → string`: vacía la cola y devuelve el reporte (resumen + cada señuelo con ID, canal y texto descifrado). `Destruir` da lo mismo como objeto `ReporteDestruccion`.

## Notas
- Las «2 máquinas compartidas» son **colaGuardado y colaEliminados** (página oficial, TDAs). La bitácora dice a cuál va cada registro.
  La spec no fija cómo se reparten; esto es una interpretación y no cambia el orden de colaGuardado.
- Como el despacho vacía los canales, para repetirlo hay que volver a clasificar en «Fases 1–2».
- Turno estricto 1 → 2 → 3, **un registro por canal por vuelta**; un canal vacío se salta. Prohibido vaciar un canal de corrido.
- `INVERTIR`: desencolar `colaGuardado` → `PilaConBicola<Registro>` → re-encolar; el registro INVERTIR se descarta.
- La destrucción **nunca** es automática: `MessageBox` Sí/No en la pantalla, el servicio solo ejecuta.
