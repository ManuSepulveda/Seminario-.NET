/*
11) ¿Para qué sirve el método Split de la clase string? Usarlo para escribir en la consola todas las
palabras (una por línea) de una frase ingresada por consola por el usuario.


📌 1) ¿Para qué sirve Split?

El método Split de string sirve para:

👉 dividir un texto en partes (substrings) usando un separador

*/

String st = Console.ReadLine ();
string [] v = st.Split (' ');
foreach (string s in v)
{
    Console.WriteLine (s);
}
