# Ciberinteligencia 2026 — Proyecto 1 · Estructuras de Datos III

App de escritorio en **C# / Windows Forms (.NET 10)** que descifra el expediente `transmisiones.txt`
en 6 fases: clasificación por canales (colas), despacho Round-Robin, destrucción de señuelos,
descifrado con pilas y un carrusel circular sobre una bicola con audio en bucle.
Todas las estructuras de datos están hechas a mano: no se usa `System.Collections` ni NuGet.

## Requisitos

- Windows 10/11 · [.NET SDK 10](https://dotnet.microsoft.com/download) (o Visual Studio 2026 con la carga «Desarrollo de escritorio .NET»).

## Empezar

```powershell
dotnet build Leonida.slnx
```

```powershell
dotnet run --project src/Leonida.App
```

```powershell
dotnet run --project pruebas/Leonida.Pruebas
```

El archivo de entrada va en [`datos/`](./datos/) (`transmisiones.txt`).

La portada tiene música de fondo (generada por código); se silencia con el botón «Música».

Para ver todas las pantallas como imágenes, sin abrir la ventana ni usar audio:

```powershell
dotnet run --project pruebas/Leonida.Pruebas -- --capturas capturas
```

## Documentación

| Documento | Para qué |
|-----------|----------|
| [`AGENTS.md`](./AGENTS.md) | **Empieza aquí**: reglas de trabajo, patrones y checklist antes de terminar. |
| [`MAP.md`](./MAP.md) | Fase → carpeta → sección de la spec, y estado de avance. |
| [`ARQUITECTURA.md`](./ARQUITECTURA.md) | Estructura por dominios, reglas de dependencia y chequeos del build. |
| [`docs/especificacion-proyecto1-csharp.md`](./docs/especificacion-proyecto1-csharp.md) | Especificación técnica completa. |
