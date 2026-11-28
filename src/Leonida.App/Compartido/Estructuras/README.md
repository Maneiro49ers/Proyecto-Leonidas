# Estructuras — TDA dinámicos propios (genéricos `<T>`)

**Spec:** `docs/especificacion-proyecto1-csharp.md` §3.1–3.4

| Archivo | TDA | Cómo |
|---------|-----|------|
| `Nodo.cs` | `Nodo<T>` | `Dato`, `Siguiente`, `Anterior`; `Limpiar()` |
| `Bicola.cs` | `Bicola<T>` | Lista doblemente enlazada: `Frente`, `Final`, `Contador` |
| `PilaConBicola.cs` | `PilaConBicola<T>` | **Composición**: `Bicola<T>` privada; Apilar/Desapilar por el frente |
| `ColaConBicola.cs` | `ColaConBicola<T>` | **Composición**: `Bicola<T>` privada; Encolar al final, Desencolar del frente |

## Notas
- Un TDA por archivo, con el nombre exacto que pide la especificación.
- Prohibido `System.Collections.*` y LINQ: el build falla si aparecen (`scripts/verificar-restricciones.ps1`).
- `Recorrer()` devuelve `T[]` para la GUI sin alterar la estructura (también en Pila y Cola).
- Los nombres de las operaciones son los de la **página oficial del proyecto** (https://diegotineo.github.io/P1D3/#/tdas): `EliminarFrente/EliminarFinal`, `EstaVacia()`, `Cantidad` (propiedad), `Recorrer()/RecorrerInverso()`, `VerTope()`, `VerFrente()`. `Nodo.Limpiar()` y `ColaConBicola.VerFinal()` son extras.
- Extraer/Ver sobre vacía devuelve `default(T)`; por eso el retorno es `T?`. Preguntar `EstaVacia()` antes de extraer.
