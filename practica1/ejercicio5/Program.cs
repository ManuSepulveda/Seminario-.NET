/* 
5) Idem. al ejercicio anterior salvo que se imprimirá un mensaje de saludo diferente según sea el
nombre ingresado por el usuario. Así para “Juan” debe imprimir “¡Hola amigo!”, para “María” debe
imprimir “Buen día señora”, para “Alberto” debe imprimir “Hola Alberto”. En otro caso, debe
imprimir “Buen día ” seguido del nombre ingresado o “¡Buen día mundo!” si se ha ingresado una línea
vacía.

a) utilizando if ... else if
b) utilizando switch

*/
string st= Console.ReadLine ();
if (st == "Juan")
{
    Console.WriteLine("¡Hola amigo");
}
else
{
    if (st == "Maria")
    {
        Console.WriteLine ("Buen día señora");
    }
    else
    {
        if (st == "Alberto")
        {
            Console.WriteLine ("Hola Alberto");
        }
        else
        {
            if (st != "")
            {
                Console.WriteLine ("buen dia "+ st);
            }
            else
            {
                Console.WriteLine ("Hola Mundo");
            }
        }
    }
}

switch (st)
{
    case "Juan":
        Console.WriteLine("¡Hola amigo");
        break;
    case "Maria":
        Console.WriteLine ("Buen día señora");
        break;
    case "Alberto":
        Console.WriteLine ("Hola Alberto");
        break;
    case "":
        Console.WriteLine ("Hola Mundo");
        break;
    default:
        Console.WriteLine("Holaaaaa "+ st);
        break;


}