# Guion de grabación · Library Sort

Duración objetivo de 17 minutos. Los tiempos son una pauta de ensayo. Ajusta las pausas y la demostración para terminar entre 15 y 20 minutos.

## 00:00–01:15 · Portada e introducción

Muestra la diapositiva 1 y tu cámara.

Hola, soy Giovani Moreno, estudiante de Ingeniería en Informática del TecNM Campus Monclova. En esta presentación de Estructura de Datos voy a explicar Library Sort, también conocido como ordenamiento por inserción con huecos. Revisaré su funcionamiento, sus propiedades y su complejidad. Después mostraré una implementación genérica en C# con .NET 10 y una prueba de rendimiento realizada desde la consola.

Ordenar datos es una operación frecuente cuando buscamos registros o queremos presentar información de forma organizada. El método de hoy resulta interesante porque reserva espacios libres entre los elementos. Esa decisión cambia el trabajo necesario para insertar un nuevo valor. Durante la demostración veremos cómo se refleja en los movimientos y en las comparaciones.

## 01:15–05:30 · Fundamento y diagramas

Muestra las diapositivas 2, 3 y 4. Señala cada posición con el cursor.

Para entender el método podemos imaginar una secuencia de valores colocados de menor a mayor. Si todos los valores están juntos, insertar uno nuevo en medio puede obligarnos a desplazar muchos elementos. Library Sort mantiene huecos repartidos a lo largo de una zona auxiliar.

En esta primera fila tenemos 2, 7 y 9. Los puntos representan espacios libres. Supongamos que queremos insertar 4. Primero localizamos el lugar que le corresponde. La búsqueda compara el nuevo valor con elementos ocupados y reduce la región que queda por examinar. Cuando encontramos el lugar, usamos un hueco cercano. En el ejemplo el espacio ya está disponible y podemos colocar el 4 después del 2.

[Señala las dos filas. Haz una pausa breve para seguir el recorrido.]

Si el lugar estuviera ocupado, buscaríamos un hueco a la izquierda o a la derecha. Los valores intermedios se desplazarían una posición para mantener el orden. Es importante conservar el orden relativo de la secuencia que ya tenemos. Así, cuando terminemos de insertar todos los valores, podremos leerlos de izquierda a derecha.

Los espacios se van consumiendo. Por eso el algoritmo organiza las inserciones en rondas. En esta versión barajamos primero la entrada con Fisher–Yates. Después insertamos los valores hasta alcanzar el objetivo de la ronda. Al duplicar ese objetivo ampliamos la zona y redistribuimos los valores que ya estaban insertados. La última ronda puede ser más pequeña.

[Señala la diapositiva 4 y compara las filas.]

La redistribución vuelve a dejar huecos. Para hacerlo recorremos los valores ocupados en orden y calculamos posiciones espaciadas en el nuevo arreglo. El nuevo arreglo conserva la secuencia ordenada. Al terminar el proceso copiamos los valores al arreglo original.

Veamos con más detalle el desplazamiento. Imaginemos ahora que 2 y 7 están juntos y el siguiente hueco está después de 7. Para colocar 4 podemos mover 7 una posición hacia la derecha y escribir 4 en la posición liberada. Si el hueco estuviera a la izquierda, podríamos desplazar una parte de la secuencia hacia ese lado. En el código se busca un hueco en cada dirección y se elige el desplazamiento más corto cuando ambos están disponibles.

La búsqueda trabaja sobre posiciones físicas del arreglo. Algunas posiciones están vacías y el programa las inspecciona para encontrar un valor ocupado. Una marca booleana permite distinguir un hueco de un valor válido. Esto es importante porque cero, una cadena vacía o el valor predeterminado de un tipo pueden ser datos legítimos.

También podemos ver por qué redistribuir ayuda. Si insertamos repetidamente cerca de un extremo, los huecos de esa zona pueden agotarse. Los desplazamientos empiezan a crecer. Al ampliar la zona y repartir de nuevo los valores, recuperamos espacio entre ellos. El trabajo de repartir tiene un coste que se incorpora a la medición.

La implementación es iterativa. Usa ciclos para recorrer los datos y no necesita llamadas recursivas. Es un algoritmo basado en comparaciones porque decide la posición mediante un comparador. Necesita memoria auxiliar proporcional al tamaño de los datos, por lo que no es in-place bajo la definición de espacio auxiliar constante. Tampoco garantiza estabilidad. Si dos registros tienen la misma clave, el barajado puede cambiar su orden relativo.

## 05:30–07:45 · Casos de uso

Muestra la diapositiva 5.

Este método permite estudiar cómo se intercambian memoria y trabajo de inserción. Los huecos ofrecen oportunidades para evitar desplazamientos largos. La búsqueda binaria ayuda a encontrar la zona donde debe quedar cada valor.

El orden inicial puede influir en otros métodos de inserción. Aquí barajamos los datos, así que una entrada ordenada y otra invertida pueden producir resultados similares en operaciones. Ese comportamiento tiene un coste adicional y debemos considerarlo al interpretar la prueba.

Si tenemos muy poca memoria disponible, la zona auxiliar puede ser una desventaja. Si necesitamos conservar el orden original de registros con claves iguales, esta versión tampoco satisface ese requisito. En una aplicación real conviene medir con datos representativos antes de elegir el algoritmo.

Para un conjunto pequeño, la asignación del arreglo auxiliar y el barajado pueden pesar más que el ahorro de movimientos. Con conjuntos mayores interesa observar tanto las operaciones como el tiempo. Una comparación entre cadenas largas puede costar más que una comparación entre enteros. Por eso los resultados de la consola, que utiliza enteros, no predicen directamente los tiempos de palabras.

La distribución de valores repetidos también importa. Los elementos equivalentes se insertan después de los equivalentes presentes. El barajado cambia su orden original. Si los datos representan registros con una clave repetida y el orden de llegada es importante, habría que elegir una solución estable o conservar una clave adicional que represente ese orden.

## 07:45–10:15 · Complejidad

Muestra la diapositiva 6.

La búsqueda binaria reduce el intervalo de búsqueda de forma sucesiva. Si los huecos están bien distribuidos, localizar una posición requiere un número de pasos proporcional al logaritmo del tamaño. Las inserciones cercanas a un hueco desplazan pocos valores. Con un orden de inserción aleatorio y los supuestos del análisis original, el coste total es O de n log n con alta probabilidad.

La redistribución de una ronda con m elementos cuesta O de m. Los tamaños crecen aproximadamente como 2, 4, 8 y así sucesivamente. Al sumar esas cantidades obtenemos O de n. El barajado y la copia final también requieren tiempo lineal.

Para el caso promedio, con rangos distintos y una permutación aleatoria, se expresa el coste esperado del método como theta de n log n bajo sus supuestos. El peor caso puede llegar a O de n al cuadrado cuando se acumulan recorridos o desplazamientos largos. En nuestra versión, incluso en una distribución favorable, se hacen búsquedas binarias en zonas que crecen con el tamaño. Cada búsqueda necesita trabajo logarítmico para reducir el intervalo o inspeccionar huecos. El mejor caso se expresa como theta de n log n bajo este modelo. El barajado y la copia final agregan trabajo lineal.

La memoria auxiliar es O de n. Durante la redistribución pueden coexistir dos arreglos de valores y sus marcas de ocupación. El artículo de Bender, Farach-Colton y Mosteiro desarrolla el análisis probabilístico. La semilla fija de nuestra implementación facilita repetir la prueba y limita la interpretación de esa garantía ante entradas adversarias.

Podemos relacionar la fórmula con una tabla de tamaños. Si duplicamos n, el término n se duplica y el logaritmo en base dos aumenta en uno. Así, para n igual a mil, el factor logarítmico es cercano a diez. Para dos mil es cercano a once. El trabajo esperado crece algo más del doble. Las constantes y las operaciones de memoria pueden cambiar la proporción observada en milisegundos.

Las letras omega, theta y O describen cotas matemáticas. Omega expresa una cota inferior, O una superior y theta una cota ajustada. Al hablar de mejor caso, promedio y peor caso debemos indicar qué conjunto de entradas estamos considerando. Aquí el análisis aleatorio supone un orden de inserción uniforme. La semilla fija usada en la prueba hace que la ejecución sea repetible.

En la memoria podemos contar una zona de valores y una zona de marcas. Ambas crecen proporcionalmente a n. Durante una ronda pueden coexistir las zonas anterior y nueva. Como sus tamaños son proporcionales a n, el espacio auxiliar sigue siendo lineal.

## 10:15–13:30 · Código C# .NET 10

Abre LibrarySort.Core/LibrarySorter.cs y muestra la diapositiva 7.

La función Sort recibe un arreglo genérico T. El parámetro IComparer de T define cómo comparar dos elementos. Si no proporcionamos uno, usamos Comparer de T punto Default. Esto permite trabajar con enteros, double, decimal, caracteres y cadenas. Para texto, el comparador predeterminado depende de la cultura del proceso. Podemos proporcionar StringComparer.Ordinal si queremos un criterio ordinal.

[Señala la firma y el bloque de barajado.]

El cronómetro empieza antes de preparar el algoritmo. El primer ciclo realiza el barajado. Cada intercambio entre posiciones distintas incrementa el contador de intercambios y agrega dos movimientos.

[Señala el ciclo de búsqueda y la condición beforeOrEqual.]

En la búsqueda comparamos un valor ocupado con el valor que vamos a insertar. Si el sentido es ascendente avanzamos cuando el valor existente es menor o igual. En descendente avanzamos cuando es mayor o igual. El código examina el signo de la comparación. Así evitamos negar un entero que podría tener el valor mínimo permitido.

El arreglo occupied indica qué posiciones contienen valores. Si hace falta espacio, el ciclo de desplazamiento copia valores hasta encontrar un hueco. Al llegar al objetivo de la ronda se crea una zona mayor y se redistribuyen los valores.

[Señala la copia final y SortMetrics.]

Las comparaciones cuentan llamadas al comparador. Los movimientos cuentan escrituras de valores en los arreglos del algoritmo. Las marcas booleanas quedan fuera de esa cuenta. El tiempo se obtiene con Stopwatch y se convierte a milisegundos usando su frecuencia. La copia final devuelve el resultado en el arreglo recibido.

Hay una separación entre la biblioteca y las aplicaciones. La consola prepara los escenarios, mientras Windows Forms convierte el texto de entrada al tipo elegido. Ambas llaman a la misma función de ordenamiento. Esto permite que las pruebas de consola evalúen el mismo algoritmo que se utiliza en la demostración visual.

En las pruebas automáticas se incluyen arreglos vacíos, un solo elemento, valores repetidos y límites de enteros. También se generan entradas pequeñas con una semilla conocida. El resultado se compara con una copia ordenada por la biblioteca estándar. Esa referencia sirve para detectar errores y queda fuera del algoritmo principal.

## 13:30–17:00 · Demostración y benchmark

Abre Windows Forms. Usa la terminal preparada para la consola.

[Durante aproximadamente 1 minuto y 45 segundos.]

Aquí puedo elegir el tipo de datos y el sentido. Empezaré con enteros. Pulso Generar ejemplo y después Ordenar. A la izquierda están los datos originales y a la derecha el resultado. Voy a cambiar a descendente para verificar el sentido. Ahora seleccionaré Double y Decimal. Los ejemplos usan punto decimal. También puedo probar caracteres y palabras. La barra inferior muestra las comparaciones, los movimientos, los intercambios y el tiempo. Si tengo un archivo de valores simples, puedo cargarlo desde un TXT.

[Alterna los cinco tipos y los dos sentidos. Muestra al menos una carga o una edición manual.]

[Durante aproximadamente 1 minuto y 15 segundos.]

En la consola ejecuto el banco en modo Release. Las pruebas incluyen 100, 1 000, 10 000, 50 000 y 100 000 elementos. Para cada tamaño se preparan datos aleatorios, ordenados e inversos. Se prueban ambos sentidos. Hay tres calentamientos y cinco mediciones. Cada salida se valida contra una referencia. La consola informa la mediana y guarda las mediciones individuales en un CSV.

[Ejecuta el comando o muestra la ejecución y abre resumen.csv.]

En la ejecución incluida, con 10 000 elementos aleatorios ascendentes se midieron 3.251 milisegundos y 119 890 comparaciones. Con 100 000 se observaron 47.950 milisegundos y 1 530 975 comparaciones. Son resultados de este equipo y pueden variar al repetir la prueba.

[Últimos 30 segundos.]

Las comparaciones crecieron aproximadamente 12.77 veces al multiplicar el tamaño por diez. La razón basada en n log n es cercana a 12.5. La tendencia es compatible con la teoría para estas muestras. Library Sort utiliza memoria adicional para reducir desplazamientos. Gracias por su atención.

## Preparación de la grabación

- Abre la presentación, el código, Windows Forms y una terminal antes de grabar.
- Configura la captura en 1920 × 1080 o superior y comprueba el micrófono con una prueba breve.
- Ensaya con cronómetro. Ajusta la velocidad y las pausas para mantenerte entre 15 y 20 minutos.
- Usa el comando del README para ejecutar el banco. Ten resumen.csv abierto por si la ejecución tarda.
- Revisa el video final completo antes de subirlo a YouTube. Confirma duración, resolución y audio.


