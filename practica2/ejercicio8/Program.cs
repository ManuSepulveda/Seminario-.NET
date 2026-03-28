/*
📌 1) ¿Qué es StringBuilder?
StringBuilder es una clase del espacio de nombres System.Text que permite modificar cadenas de texto sin crear nuevos objetos constantemente.
📌 🧠 Diferencia clave con string
👉 string: Es inmutable Cada vez que lo modificás → se crea un nuevo objeto
👉 StringBuilder: Es mutable Modifica el mismo objeto en memoria
📌 2) ¿Cuándo usar StringBuilder?
Vas a hacer muchas modificaciones de texto
Concatenaciones dentro de loops
Procesamiento de strings grandes
👉 NO usarlo cuando:
Tenés pocas operaciones
Strings simples
Código corto y directo
📌 3) Ventaja principal
✔ Mejor rendimiento
✔ Menor uso de memoria
✔ Evita crear muchos objetos innecesarios
*/
using System.Text;

StringBuilder st = new StringBuilder("");
string letra = Console.ReadLine();

while (letra != "" && letra[0] != '.')
{
    st.Append(letra[0]);
    letra = Console.ReadLine();
}

Console.WriteLine(st);