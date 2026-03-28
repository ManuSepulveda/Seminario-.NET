int x = 5;
int y = 10;

Swap(ref x, ref y);

Console.WriteLine(x); // 10
Console.WriteLine(y); // 5


void Swap(ref int a, ref int b)
{
    int aux = a;
    a = b;
    b = aux;
}
