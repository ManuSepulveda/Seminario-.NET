/*
9)Escribir un programa que lea dos palabras separadas por un blanco que terminan con <ENTER>, y
determinar si son simétricas (Ej: 'abbccd' y 'dccbba' son simétricas).
Tip: si st es un string, entonces st[0] devuelve el primer carácter de st, y st[st.Length-1]
devuelve el último carácter de st.

*/
 string st = Console.ReadLine ();
 bool simetricas = true;
 for (int i=0; i < st.Length / 2; i++) // esta bien? 
{
    if (st[i] != st[st.Length - 1 - i])
    {
        simetricas = false;
        break; // es correcto poner un break aca???
    }
}
if (simetricas)
{
    Console.WriteLine ("las palabras son simetricas");
}
else
{
        Console.WriteLine ("las palabras NO son simetricas");

}