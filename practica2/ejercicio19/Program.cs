/*
19) Idem. al ejercicio 18.a) y 18.b) pero devolviendo el resultado en un parámetro de salida void
Fac(int n, out int f)


*/

int n = int.Parse(args[0]);
int r;
factorial (n,out r);
Console.WriteLine (r);
void factorial (int n, out int r) {
    r = n;
    for (int i = n-1; i > 0 ;i--)
    {
        r *= i;
    }

}