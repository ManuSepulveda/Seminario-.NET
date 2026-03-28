/*
13) Si a y b son variables enteras, identificar el problema (y la forma de resolverlo) de la siguiente
expresión. Tip: observar qué pasa cuando b = 0.
if ((b != 0) & (a/b > 5)) Console.WriteLine(a/b);


int b = 0;
int a = 10;
if ((b != 0) & (a/b > 5)) Console.WriteLine(a/b);


el problemas es que se trata de dvidir por ser 0 , a difrencia de pascal, lenguaje que venia viendo
que lo que hace en las condiciones es primer analizar una y luego la otra, y si la primeraa no cumple 
directamente no mira la otra, siemple hablando de ands el c# al parecer revisar las dos sin importar
que no la primera falsa ya no debe jercutarse
la solucion seria:
*/
int b = 0;
int a = 10;
if (b != 0) // o tambien podrua haber usado && que es un adn con cortocircuito, tambien esta el || que es or con cortocircuito
{
    if (a/b > 5) Console.WriteLine(a/b);
}

