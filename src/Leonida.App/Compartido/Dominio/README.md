# Dominio — modelos que usan varios módulos

**Spec:** `docs/especificacion-proyecto1-csharp.md` §3.5

- `Registro.cs` — `Id`, `Canal`, `Operacion`, `Payload`. Lo produce Recepcion y lo consumen Despacho y Expediente, por eso vive aquí y no dentro de un módulo.
- Constantes de operación (`AUDIO`, `IMAGEN`, `TEXTO`, `DESTRUIR`, `INVERTIR`) en un solo sitio, para no repetir cadenas.

Lo que usa un solo módulo (p. ej. `Pagina`) va en el `Modelos/` de ese módulo.
