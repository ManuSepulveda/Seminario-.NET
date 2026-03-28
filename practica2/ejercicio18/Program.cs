int n = int.Parse(args[0]);

Console.WriteLine (factorial (n));
/*
int factorial (int n ) {
    int acumulador = n;
    for (int i = n-1; i > 0 ;i--)
    {
        acumulador *= i;
    }
    return acumulador;
}

int factorial (int n){
    int acumulador;
    if (n>1){
    acumulador = n * factorial (n-1);
    }
    else
    {
        acumulador = 1;
    }
    return acumulador;


}
*/
int factorial (int n) => (n != 0) ? (n * factorial (n-1)) : 1;