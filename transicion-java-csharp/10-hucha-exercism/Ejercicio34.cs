// Ejercicio 34. Contador de vocales.
// Enunciado: cuenta las vocales de un texto, con o sin tilde y sin distinguir mayúsculas.
// Se pasa a minúsculas y se cuenta cada letra que aparece en la lista de vocales.
public static class Ejercicio34
{
    public const string Titulo = "Contador de vocales";

    public static int ContarVocales(string texto)
    {
        const string vocales = "aeiouáéíóúü";
        return texto.ToLowerInvariant().Count(c => vocales.Contains(c));
    }

    public static bool Comprobar() =>
        ContarVocales("Murciélago") == 5 && ContarVocales("rítmo") == 2 && ContarVocales("xyz") == 0;
}
