/*

16) Escribir un programa que reciba una lista de nombres como parámetro por la línea de comandos e
imprima por consola un saludo personalizado para cada uno de ellos.
a) Utilizando la sentencia for
b) Utilizando la sentencia foreach
*/


Console.WriteLine(args [1]);




for (int i = 0; i<args.Length; i++)
{
    Console.WriteLine("hola! como estas? " + args[i]);
}

foreach (string s in args)
{
    Console.WriteLine("hola! como estas? " + s);
}
