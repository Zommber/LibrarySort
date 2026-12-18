# Informe técnico de Library Sort

## 1. Objetivo

Implementar y evaluar Library Sort, también llamado ordenamiento por inserción con huecos. La solución utiliza C# y .NET 10. Una biblioteca compartida contiene el algoritmo y dos aplicaciones lo consumen. La consola realiza las mediciones y Windows Forms permite introducir datos y observar la salida.

## 2. Fundamento

El método mantiene una secuencia ordenada dentro de un arreglo con posiciones libres. La búsqueda binaria localiza el lugar de inserción entre los valores ocupados. Cuando ese lugar está ocupado, se desplazan valores hacia el hueco más cercano. Al terminar una ronda se amplía el espacio y se redistribuyen los valores.

La versión implementada comienza con un barajado Fisher–Yates. Después inserta hasta alcanzar una cantidad objetivo y duplica esa cantidad en cada ronda, con un límite igual al tamaño de entrada. La capacidad de cada arreglo auxiliar es aproximadamente el doble de la cantidad objetivo. Un arreglo booleano distingue las posiciones ocupadas de las libres. Al finalizar, los valores se copian al arreglo recibido.

### Ejemplo conceptual

El punto representa un espacio libre. Se omite el barajado para mostrar con claridad una inserción.

| Paso | Zona auxiliar |
|---|---|
| Estado inicial | 2 · · 7 · · 9 · |
| Buscar el lugar de 4 | Entre 2 y 7 |
| Insertar | 2 4 · 7 · · 9 · |
| Insertar 6 | 2 4 6 7 · · 9 · |
| Redistribuir en una zona mayor | · 2 · 4 · 6 · 7 · 9 |

En el código real la búsqueda usa un límite superior. Los valores equivalentes se insertan después de los equivalentes presentes en ese momento. El barajado previo impide garantizar el orden original de elementos equivalentes.

### Flujo

    Inicio
      ↓
    Barajar la entrada
      ↓
    Buscar posición entre valores ocupados
      ↓
    ¿Hay un hueco en la posición?
      ├─ Sí → Insertar
      └─ No → Desplazar hacia un hueco → Insertar
      ↓
    ¿Terminó la ronda?
      ├─ No → Buscar posición del siguiente valor
      └─ Sí → ¿Quedan valores?
                ├─ Sí → Ampliar y redistribuir → Nueva ronda
                └─ No → Copiar resultado → Fin

## 3. Propiedades y usos

Es iterativo y utiliza comparaciones. Modifica el arreglo recibido, aunque requiere O(n) memoria auxiliar para los valores y las marcas de ocupación. Por ello no es in-place en el sentido de memoria auxiliar constante. Tampoco es estable en esta versión.

Los huecos reducen la necesidad de desplazar una larga secuencia en cada inserción. Es útil para estudiar la relación entre búsqueda, memoria y movimiento de datos. La aleatorización reduce la dependencia del orden inicial. En esta implementación los datos ordenados también se barajan, de modo que no existe una ruta rápida especial para entradas ya ordenadas.

Conviene evitarlo cuando la memoria auxiliar es muy limitada, se exige estabilidad o se necesita una garantía determinista de tiempo en el peor caso. Para producción se deben comparar alternativas con datos representativos.

## 4. Complejidad

En una ronda con m valores, redistribuir recorre la zona auxiliar y escribe los valores en posiciones espaciadas. El coste es O(m). Las cantidades crecen aproximadamente como 2, 4, 8, …, n. Su suma es O(n). El barajado y la copia final también cuestan O(n).

Con el orden de inserción aleatorio y los supuestos del método original, el trabajo total es O(n log n) con alta probabilidad. La búsqueda necesita O(log n) pasos cuando los huecos se encuentran a distancias acotadas, y las inserciones suelen requerir pocos desplazamientos. La demostración probabilística completa se encuentra en el artículo citado. La semilla fija de esta implementación favorece la reproducibilidad y no ofrece una garantía probabilística frente a entradas construidas con conocimiento de esa semilla.

El peor caso puede alcanzar O(n²) si se acumulan recorridos y desplazamientos largos. La búsqueda inspecciona posiciones vacías cuando es necesario. Cada inserción puede recorrer O(n) posiciones y mover O(n) valores.

En esta implementación, el mejor caso tiene una cota inferior Ω(n log n) si cada inspección de una posición cuesta tiempo constante. Durante una ronda de tamaño proporcional a n se realizan proporcionalmente n búsquedas sobre una zona de tamaño proporcional a n. Cada búsqueda reduce el intervalo aproximadamente a la mitad o inspecciona posiciones adicionales para saltarlas. Llegar a un intervalo vacío requiere Ω(log n) trabajo por búsqueda. En una distribución favorable el coste es O(n log n), por lo que el mejor caso es Θ(n log n) bajo este modelo. El barajado y la copia aportan además O(n).

Para entradas de rangos distintos en orden aleatorio se suele expresar el coste esperado del método como Θ(n log n) bajo sus supuestos. Los datos con muchos empates y la variante concreta de búsqueda pueden alterar las constantes y las garantías. Los experimentos incluidos no constituyen una demostración del caso promedio.

La memoria auxiliar es O(n). Durante una redistribución coexisten temporalmente el arreglo anterior y el nuevo. El espacio de entrada y salida se reutiliza en el arreglo recibido.

## 5. Código y métricas

LibrarySorter.Sort<T> recibe un arreglo T[], un indicador de dirección, un comparador opcional y una semilla. Comparer<T>.Default cubre int, double, decimal, char y string. Para palabras, el comparador predeterminado depende de la cultura del proceso. Se puede pasar StringComparer.Ordinal cuando se necesita un orden ordinal explícito.

En la búsqueda se compara el valor de la zona con el valor que se inserta. En sentido ascendente se avanza cuando el valor existente es menor o igual. En sentido descendente se avanza cuando es mayor o igual. La comparación se evalúa por su signo sin negar un entero potencialmente mínimo.

Las comparaciones cuentan llamadas al comparador. Los movimientos cuentan escrituras de valores en arreglos del algoritmo. Incluyen las dos escrituras de un intercambio, las inserciones, los desplazamientos, la redistribución y la copia final. No incluyen escrituras de marcas booleanas ni asignaciones a variables locales. Los intercambios cuentan exclusivamente parejas de índices distintos durante Fisher–Yates.

Stopwatch mide desde el comienzo del ordenamiento hasta la copia final. Los ticks dependen de Stopwatch.Frequency. La conversión a milisegundos multiplica los ticks por 1000 y divide entre la frecuencia.

## 6. Diseño experimental

Se probaron 100, 1 000, 10 000, 50 000 y 100 000 enteros. Para cada tamaño se generó una entrada aleatoria y se prepararon versiones ordenada e inversa. Cada escenario se ejecutó en ambos sentidos. Se realizaron tres calentamientos y cinco mediciones por combinación. Se conserva la mediana de los cinco tiempos.

La clonación de la entrada ocurre antes de iniciar el cronómetro. La validación posterior compara la salida con una referencia preparada mediante Array.Sort. La referencia se usa únicamente para preparar y verificar los casos. El algoritmo principal es propio.

La ejecución incluida se realizó en un AMD Ryzen 5 4600H, con 6 núcleos y 12 hilos. La compilación fue Release para .NET 10. El SDK disponible fue 11.0.100. El archivo mediciones.csv contiene 150 observaciones y resumen.csv contiene las 30 medianas.

### Resultados seleccionados

| Tamaño | Escenario | Dirección | Mediana ms | Comparaciones | Movimientos |
|---:|---|---|---:|---:|---:|
| 100 | Aleatorio | Ascendente | 0.080 | 538 | 563 |
| 1 000 | Aleatorio | Ascendente | 0.355 | 8 714 | 5 537 |
| 10 000 | Aleatorio | Ascendente | 3.251 | 119 890 | 60 895 |
| 50 000 | Aleatorio | Ascendente | 20.662 | 715 304 | 288 166 |
| 100 000 | Aleatorio | Ascendente | 47.950 | 1 530 975 | 576 884 |
| 100 000 | Ordenado | Ascendente | 48.254 | 1 531 191 | 577 301 |
| 100 000 | Inverso | Ascendente | 48.952 | 1 531 283 | 577 362 |
| 100 000 | Aleatorio | Descendente | 50.956 | 1 530 998 | 576 891 |

Entre 10 000 y 100 000 elementos aleatorios ascendentes, el tamaño se multiplica por 10 y las comparaciones aproximadamente por 12.77. La razón teórica basada en n log₂ n es aproximadamente 12.5. Esta cercanía resulta compatible con el crecimiento esperado. El tiempo medido también incluye asignaciones, acceso a memoria y el coste de instrumentación.

Los escenarios ordenado e inverso muestran cantidades parecidas de comparaciones después del barajado. Las diferencias pequeñas de tiempo pueden depender de la carga del sistema, el compilador JIT y la memoria caché. Las mediciones de tamaños pequeños son especialmente sensibles al ruido. La semilla fija reproduce la misma secuencia de barajado en cada repetición. Para estudiar la variabilidad aleatoria se requieren varias semillas independientes.

## 7. Conclusiones

La implementación ordena los tipos solicitados en ambos sentidos y registra las operaciones definidas. Las pruebas automáticas contrastaron 514 resultados con una referencia. El benchmark completo validó cada salida antes de guardar las mediciones.

Los resultados muestran una tendencia compatible con n log n en las entradas probadas. La memoria auxiliar y la redistribución son costes importantes. Las mediciones por sí solas no prueban una cota asintótica ni permiten afirmar que el método sea más rápido que todas las alternativas.

## Referencia

Michael A. Bender, Martín Farach-Colton y Miguel Mosteiro. Insertion Sort is O(n log n). Theory of Computing Systems, 39, 2006. Versión disponible en https://arxiv.org/abs/cs/0407003

