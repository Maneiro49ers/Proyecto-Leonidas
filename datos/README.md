# datos — archivos de entrada

`transmisiones.txt` es el archivo **oficial** de la página del proyecto (https://diegotineo.github.io/P1D3/transmisiones.txt, 7,2 MB: 49 líneas, 19 imágenes JPEG, 19 textos numerados, 5 señuelos, 5 INVERTIR y un audio MP3 de ≈ 225 s). Lo usa la prueba `PruebasArchivoOficial` y las capturas. Formato de cada línea: `(Id)[Canal]<OPERACION>{Payload}`
con operaciones `AUDIO`, `IMAGEN`, `TEXTO`, `DESTRUIR`, `INVERTIR` (spec §4.2).

`transmisiones-ejemplo.txt` es un expediente de prueba (13 líneas: 3 PNG, 1 WAV, 5 TEXTO invertidos,
3 DESTRUIR y 1 INVERTIR en los 3 canales). Está ordenado para que, tras el Round-Robin, el jammer
deje colaGuardado como AUDIO, IMG1, T1, T2, IMG2, T3, T4, IMG3, T5 (páginas 1–5 en orden).
Lo usan las pruebas automáticas. Se regenera con:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/generar-ejemplo.ps1
```
