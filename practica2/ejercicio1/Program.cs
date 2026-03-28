/*
1) Sea el siguiente código:

El tipo object es un tipo referencia, por lo tanto luego de la sentencia o2 = o1 ambas variables están
apuntando a la misma dirección. ¿Cómo explica entonces que el resultado en la consola no sea “Z Z”?


respueta: porque c# no es como pascal que utiliza la direccion y modifica el valor, en este lenguaje lo
que se hace es asignar el nuevo valor en un espacio libre de la memoria y cambiar la dreccion del objeto
al nuevo valor, IMPORTANTE es porque los strings son inmutables, es decir, no pueden modificar su valor,
por lo tanto lo que hace el lenguaje si no puede modificar su valor es crear un nuevo string con el valor
modifica y hacer que el objeto lo apunte
es decir lo que se cambia no es el contenido si no de la direccion ya que el contenido de los strings
no varia


*/

object o1 = 1;
object o2 = o1;
o2 = 7;
Console.WriteLine(o1 + " " + o2);