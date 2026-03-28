/*👇

📌 1) Diferencia entre Write() y WriteLine()

Los métodos Write() y WriteLine() pertenecen a la clase System.Console y se utilizan
 para mostrar información en la consola.

Write():
Muestra el texto en la consola sin agregar un salto de línea al final.
Esto significa que el siguiente contenido que se imprima continuará en la misma línea.

WriteLine():
Muestra el texto en la consola y agrega automáticamente un salto de línea al final.
Esto provoca que el siguiente contenido se imprima en una nueva línea.

👉 En resumen:
La diferencia principal es que WriteLine() incluye un salto de línea al final, mientras 
que Write() no.

📌 2) ¿Cómo funciona ReadKey()?

El método ReadKey() también pertenece a la clase System.Console y se utiliza para detener
 la ejecución del programa hasta que el usuario presione una tecla.

Características principales:

Espera la presión de una tecla cualquiera (no hace falta presionar Enter).

Devuelve un objeto con información sobre la tecla presionada.

Se usa comúnmente para:

Pausar el programa

Leer entrada del usuario tecla por tecla

👉 En resumen:
ReadKey() permite interactuar con el usuario y controlar el flujo del programa esperando 
una acción.

*/
Console.Write ("Hola ");
Console.ReadKey ();
Console.Write ("mundo");