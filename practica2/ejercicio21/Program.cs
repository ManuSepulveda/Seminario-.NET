/*


21) Codificar el método Imprimir para que el siguiente código produzca la salida por consola que se
observa. Considerar que el usuario del método Imprimir podría querer más adelante imprimir otros
datos, posiblemente de otros tipos pasando una cantidad distinta de parámetros cada vez que invoque el
método. Tip: usar params


*/

imprimir(1, "casa", 'A', 3.4, DayOfWeek.Saturday);
imprimir(1, 2, "tres");

void imprimir(params object[] v)
{
    foreach (object s in v)
    {
        Console.Write(s + " ");
    }
    Console.WriteLine();
}
