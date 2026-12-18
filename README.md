# Library Sort (Gapped Insertion Sort) en C# · Windows Forms

Solución de Visual Studio con la implementación de Library Sort, una aplicación
Windows Forms para visualizarlo y un proyecto de pruebas.

## Contenido

| Proyecto | Descripción |
|---|---|
| `src/LibrarySort.Core` | Biblioteca con el algoritmo (`LibrarySorter`, `Shelf<T>`, `SortStats`, `StepInfo<T>`, `InsertionSortBaseline`). |
| `src/LibrarySort.WinForms` | Aplicación de escritorio: visualizador paso a paso, benchmark y pantalla «Acerca de». |
| `tests/LibrarySort.Tests` | Pruebas unitarias con xUnit. |

## Requisitos

- Windows 10 u 11.
- Visual Studio 2022 (17.8 o superior) con la carga de trabajo **Desarrollo de escritorio de .NET**, o bien el **SDK de .NET 8**.

## Cómo ejecutar

**Con Visual Studio**

1. Abre `LibrarySort.sln`.
2. Selecciona el perfil **LibrarySort.WinForms** en el selector de inicio y pulsa **F5**. Si no aparece, haz clic derecho en ese proyecto y elige **Establecer como proyecto de inicio**.
3. Pulsa **F5**.

**Con la línea de comandos**

```bash
dotnet run --project src/LibrarySort.WinForms
dotnet test
```

## Qué hace la aplicación

- **Visualizador:** escribe números separados por coma (o pulsa «Aleatorio»), elige ε y pulsa **Paso a paso**. El estante se dibuja con los huecos punteados, el elemento recién insertado en verde, y puedes avanzar, retroceder o usar el modo automático. **Ordenar** muestra el resultado, los desplazamientos, los rebalanceos y el tiempo.
- **Benchmark:** compara Library Sort, Insertion Sort y `Array.Sort` con 1 000 a 32 000 números aleatorios, mostrando tiempos y desplazamientos.
- **Acerca de:** resumen del algoritmo y su complejidad.

## Uso de la biblioteca

```csharp
using LibrarySort.Core;

var ordenado = LibrarySorter.Sort(new[] { 9, 3, 7, 1, 8, 2, 5 });
// [1, 2, 3, 5, 7, 8, 9]

var stats = new SortStats();
LibrarySorter.Sort(datos, eps: 2, stats: stats);
Console.WriteLine($"{stats.Shifts} desplazamientos, {stats.Rebalances} rebalanceos");
```

Parámetros de `Sort<T>`: `eps` (entero ≥ 1), `comparer` (opcional), `stats`
(opcional) y `onStep` (opcional, recibe cada paso para visualizarlo).

## Cómo funciona

1. Estante con huecos intercalados, de tamaño `(1+ε)·2·k` en cada ronda.
2. Búsqueda binaria (saltando huecos) para hallar el punto de inserción.
3. Inserción directa si hay hueco; si no, desplazamiento local al hueco más cercano.
4. Rebalanceo al terminar cada ronda (1, 2, 4, 8… elementos).

Complejidad: promedio O(n log n), peor caso O(n²), mejor caso O(n), espacio O(n). Es estable.

> `Array.Sort` siempre será más rápido en tiempo de reloj. El valor de esta
> implementación es didáctico: muestra cómo los huecos reducen los desplazamientos.
