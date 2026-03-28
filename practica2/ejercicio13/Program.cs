/*
13) ¿Cuál es la salida por consola si no se pasan argumentos por la línea de comandos?
Console.WriteLine(args == null);
Console.WriteLine(args.Length);



📌 3) 🧠 Explicación (clave)

👉 En C#, el parámetro args:

string[] args

🔹 NUNCA es null

👉 El runtime (C#) siempre lo inicializa

🔹 Entonces:

Si no pasás argumentos:

args = new string[0];

👉 Es un array vacío, no null
*/
Console.WriteLine(args == null);
Console.WriteLine(args.Length);
