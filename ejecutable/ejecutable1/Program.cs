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
