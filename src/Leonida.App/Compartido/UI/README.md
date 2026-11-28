# UI — tema «atardecer neón» y controles propios

- `Tema` — paleta, familias y fuentes. **Única** fuente de colores y tipografía (Impact + Bahnschrift, ya instaladas en Windows; con respaldo si faltan).
- `Controles` — fábrica: `Boton`, `Lista`, `Etiqueta`, `Barra`, `ListaConTitulo`. Usar esto en las pantallas.
- `BotonNeon` (estilos Principal / Normal / Peligro), `ListaHud` (filas alternadas + barra de color por operación; llenar con `Rellenar`), `TarjetaHud` (esquinas cortadas + línea de acento), `BarraPestanas` (pestañas hechas con botones, con marca ✓).
- `ColorOperacion` — color de AUDIO / IMAGEN / TEXTO / DESTRUIR / INVERTIR. `Pintura` — ayudas GDI+ (formas, texto con contorno). `TemaOscuro` — barras de desplazamiento oscuras.

## Notas
- Los controles propios derivan de los de WinForms: teclado, foco y accesibilidad siguen funcionando.
- Propiedades públicas de un control propio: `[Browsable(false)]` + `[DesignerSerializationVisibility(Hidden)]` (el analizador WFO1000 lo exige).
