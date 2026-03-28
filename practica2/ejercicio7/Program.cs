/*
7) ¿Cuál es la salida por consola del siguiente fragmento de código? ¿Por qué la tercera y sexta línea
producen resultados diferentes?
*/
char c1 = 'A';
char c2 = 'A';
Console.WriteLine(c1 == c2); // mira el cotenido de char y comprara, son iguales = true
object o1 = c1;
object o2 = c2;
Console.WriteLine(o1 == o2); //al hacer boxing se crean dos objetos distintos y el operador == compara referencias, por eso da false.