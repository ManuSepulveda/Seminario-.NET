/*
11) Comprobar el funcionamiento del siguiente fragmento de código, analizar el resultado y contestar
las preguntas.

a) ¿Qué se puede concluir respecto del operador de división “/” ?
b) ¿Cómo funciona el operador + entre un string y un dato numérico?
*/
Console.WriteLine("10/3 = " + 10 / 3);
Console.WriteLine("10.0/3 = " + 10.0 / 3);
Console.WriteLine("10/3.0 = " + 10 / 3.0);
int a = 10, b = 3;
Console.WriteLine("Si a y b son variables enteras, si a=10 y b=3");
Console.WriteLine("entonces a/b = " + a / b);
double c = 3;
Console.WriteLine("Si c es una variable double, c=3");
Console.WriteLine("entonces a/c = " + a / c);

/*
    a- se puede concluir que la dvision a pesar de ser una unica operacion dependiendo del tipo de datos que
    se utilizen o la finalidad del tipo de dato de resultado se puede obtner un valor o otro, es decir,
    la division puede ser usada como una division entera o completa.

    b- el operador + entre un string y un dato numerico lo que haces es trabjor ese dato numerico en su version
    string para poder encatenarlo en un unico string, es decir, traforma los dos datos diferentes los transforma
    en datos compaitles en este caso string y los encatena

*/
