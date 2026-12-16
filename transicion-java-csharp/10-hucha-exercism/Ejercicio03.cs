// Ejercicio 03. Invertir una cadena.
// Enunciado: devuelve el texto con los caracteres en orden inverso.
// string es inmutable, así que se copia a char[], se invierte con Array.Reverse y se vuelve a crear el string.
public static class Ejercicio03
{
    public const string Titulo = "Invertir una cadena";

    public static string Invertir(string texto)
    {
        char[] caracteres = texto.ToCharArray();
        Array.Reverse(caracteres);
        return new string(caracteres);
    }

    public static bool Comprobar() =>
        Invertir("hola") == "aloh" && Invertir("") == "";
}
