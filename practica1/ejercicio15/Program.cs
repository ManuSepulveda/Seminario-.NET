/*
15) ¿Cuál es el problema del código siguiente y cómo se soluciona?


int i = 0;
for (int i = 1; i <= 10;)
{
Console.WriteLine(i++);
}


la solucion que yo encontre es eliminiar la variable i delcada en el bloque afuera del for
o no declarar la varable local del for dentro de la condicion, 
C# no te deja tener dos variables con el mismo nombre en el mismo ámbito (scope)
*/
int i = 0;
for (i = 1; i <= 10;)
{
Console.WriteLine(i++);
}
