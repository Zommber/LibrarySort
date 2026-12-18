# Proyecto final · Library Sort

Solución C# para .NET 10 con biblioteca compartida, consola de benchmarking y aplicación Windows Forms.

## Requisitos

Windows y el SDK de .NET 10. Visual Studio 2022 actualizado o Visual Studio 2026 con la carga de trabajo de escritorio de .NET. También se puede usar la CLI.

## Abrir y ejecutar

Abre LibrarySort.sln o usa una terminal situada en esta carpeta.

    dotnet build LibrarySort.sln -c Release
    dotnet run --project LibrarySort.WinForms -c Release
    dotnet run --project LibrarySort.Console -c Release -- --self-test
    dotnet run --project LibrarySort.Console -c Release -- --output mediciones-nuevas.csv

Para una ejecución breve usa `--quick`. La aplicación de consola valida cada resultado contra una copia ordenada mediante Array.Sort. Esta referencia se usa únicamente para preparar escenarios, verificar resultados y calcular medianas de tiempos.

## Interfaz

Elige el tipo y el sentido. Genera un ejemplo, escribe valores separados por líneas o comas, o carga un TXT/CSV de valores simples. Para números decimales usa punto. Los archivos con más de 2 000 elementos se muestran parcialmente y se ordenan completos. Pulsa Ordenar para ver los datos y las métricas. Los CSV con campos entre comillas o separadores dentro de palabras no se interpretan como CSV estructurado.

## Estructura

- LibrarySort.Core/LibrarySorter.cs contiene el algoritmo genérico y sus métricas.
- LibrarySort.Console/Program.cs contiene las pruebas y el banco.
- LibrarySort.WinForms/Program.cs contiene la interfaz.
- mediciones.csv contiene las 150 mediciones individuales.
- resumen.csv contiene las medianas de las 30 combinaciones.
- materiales/ contiene las diapositivas, el análisis y el guion de grabación.

## Método y métricas

Library Sort inserta valores en una zona con huecos. Se baraja la entrada con Fisher–Yates, se busca el límite superior mediante búsqueda binaria sobre posiciones ocupadas y se desplazan valores hacia un hueco cercano cuando hace falta. Al duplicar el número insertado se crea una zona mayor y se redistribuyen los valores. Al final se copia la secuencia al arreglo recibido.

Una comparación es una llamada a IComparer<T>. Un movimiento es una escritura de un valor T en un arreglo del algoritmo, incluidos el barajado, los desplazamientos, la redistribución y la copia final. Un intercambio del barajado entre índices distintos cuenta como un intercambio y dos movimientos. Las escrituras del arreglo de ocupación no cuentan como movimientos de valores. Los ticks proceden de Stopwatch y no son ticks de 100 ns necesariamente.

El comparador predeterminado se aplica a int, double, decimal, char y string. Para textos, el orden predeterminado depende de la cultura del proceso. La API acepta un IComparer<T> personalizado. La implementación es iterativa, usa O(n) memoria auxiliar y no garantiza estabilidad debido al barajado.

## Reproducibilidad

El banco utiliza tamaños 100, 1 000, 10 000, 50 000 y 100 000, tres escenarios y dos sentidos. Hay tres calentamientos y cinco mediciones por combinación. La clonación de la entrada y la validación quedan fuera del cronómetro. El tiempo incluye barajado, asignaciones, búsqueda, movimientos y copia final. Se usa una semilla fija para la generación y otra para el barajado. Las repeticiones miden el mismo caso. La mediana reduce la influencia de valores extremos y sigue dependiendo de la carga y del equipo.

La ejecución incluida se realizó en un AMD Ryzen 5 4600H, con 6 núcleos y 12 hilos, compilación Release y destino net10.0. El SDK disponible era 11.0.100 y el entorno de ejecución .NET 10 estaba instalado. Se obtuvieron 514 validaciones correctas.

## Fuente teórica

Bender, M. A., Farach-Colton, M. y Mosteiro, M. (2006). Insertion Sort is O(n log n). Theory of Computing Systems, 39. Versión disponible en https://arxiv.org/abs/cs/0407003

## Entrega

El nombre de portada se tomó del guion anterior del repositorio, Giovani Moreno. Puede editarse en la diapositiva inicial y el guion. La grabación y publicación en YouTube quedan pendientes de realizar por el alumno. No se modificó ni se publicó el repositorio remoto anterior.
