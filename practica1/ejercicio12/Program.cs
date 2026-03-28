/*
12) Escribir un programa que imprima todos los divisores de un número entero ingresado desde la
consola. Para obtener el entero desde un string st utilizar int.Parse(st).
*/

using System.Runtime.CompilerServices;

string st = Console.ReadLine ();
int num = int.Parse (st);
for (int i=1;i <= num; i++)
{
    if (num % i == 0)
    {
        Console.WriteLine (i + " es divisor de " + num);
    }
}