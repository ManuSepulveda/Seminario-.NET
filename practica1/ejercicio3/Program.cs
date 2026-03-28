/* 
📌 ¿Qué hace el @ en un string?

En C#, poner @ delante de un string lo convierte en un string literal verbatim.

👉 Esto significa que:

❌ NO se interpretan las secuencias de escape

✔ El texto se toma tal cual está escrito

3) El carácter @ delante de un string desactiva los códigos de escape.
 Probar el siguiente fragmento de código, eliminar el carácter @ y utilizar las secuencias 
 de escape necesarias para que el programa siga funcionando de igual manera

 string st = @"c:\windows\system";
Console.WriteLine(st);

*/

string st = "c:\\windows\\system";
Console.WriteLine(st);
st = @"c:\windows\system";
Console.WriteLine(st);