/*
14) Utilizar el operador ternario condicional para establecer el contenido de una variable entera con el
menor valor de otras dos variables enteras.
*/
int a = int.Parse(Console.ReadLine ());
int b = int.Parse(Console.ReadLine ());
int c = (a <=b ) ? a: b;
Console.WriteLine (c);