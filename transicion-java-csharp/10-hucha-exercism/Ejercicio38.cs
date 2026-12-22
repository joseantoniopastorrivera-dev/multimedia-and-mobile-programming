// Ejercicio 38. Rotación de una cadena.
// Enunciado: desplaza los caracteres hacia la derecha tantos pasos como indique; un número negativo desplaza hacia la izquierda.
// El paso se reduce a un valor entre 0 y la longitud antes de cortar el texto en dos partes.
public static class Ejercicio38
{
    public const string Titulo = "Rotación de una cadena";

    public static string Rotar(string texto, int pasos)
    {
        if (texto.Length == 0) return texto;

        int k = ((pasos % texto.Length) + texto.Length) % texto.Length;
        return texto.Substring(texto.Length - k) + texto.Substring(0, texto.Length - k);
    }

    public static bool Comprobar() =>
        Rotar("abcdef", 2) == "efabcd" && Rotar("abcdef", -2) == "cdefab" && Rotar("", 3) == "";
}
