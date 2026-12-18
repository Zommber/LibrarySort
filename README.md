# Library Sort

Proyecto final de Estructura de Datos del TecNM Campus Monclova.

## Proyecto final en .NET 10

La solución se encuentra en [proyecto-final](proyecto-final/README.md). Incluye la biblioteca genérica, la consola de benchmarking y Windows Forms.

- [Presentación corregida](proyecto-final/materiales/LibrarySort.pptx)
- [Guion de exposición](proyecto-final/materiales/Guion-video.md)
- [Informe técnico](proyecto-final/materiales/Informe.md)
- [Mediciones individuales](proyecto-final/mediciones.csv)
- [Resumen de mediciones](proyecto-final/resumen.csv)

Desde la raíz del repositorio, con el SDK de .NET 10 instalado

```powershell
dotnet build proyecto-final/LibrarySort.sln -c Release
dotnet run --project proyecto-final/LibrarySort.WinForms -c Release
dotnet run --project proyecto-final/LibrarySort.Console -c Release -- --self-test
dotnet run --project proyecto-final/LibrarySort.Console -c Release -- --output mediciones-nuevas.csv
```

La solución anterior se conserva en la raíz. Su documentación está en [docs/README-version-anterior.md](docs/README-version-anterior.md).
