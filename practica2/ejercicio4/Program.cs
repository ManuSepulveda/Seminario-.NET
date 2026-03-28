/*
4) Resolver los errores de compilación en el siguiente fragmento de código. Utilizar el operador as
cuando sea posible.
object o = "Hola Mundo!";
string st = o;
int i = 12;
byte b = i;
double d = i;
float f = d;
o = i;
i = o + 1;
*/
object o = "Hola Mundo!";
string st = o as string;
int i = 12;
byte b = (byte)i;
double d = i;
float f = (float)d;
o = i;
i = (int) o + 1;

/* 
📌 🔥 Entonces la idea correcta es: as devuelve null si falla solo funciona con tipos que puedan ser null
int? lo permite, pero no fue creado por eso
📌 4) 💡 Pista para mejorar tu explicación
Podrías decir:
El operador as solo puede usarse con tipos referencia
 o tipos anulables (T?), ya que devuelve null si la conversión falla.
 */