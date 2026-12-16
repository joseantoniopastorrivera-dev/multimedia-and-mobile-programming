// Ejercicio 31. Anagramas.
// Enunciado: de una lista de candidatas, devuelve las que tienen las mismas letras que la palabra dada,
// sin contar la propia palabra. Dos palabras son anagramas si, ordenadas sus letras, son iguales.
// La "firma" de cada palabra son sus letras en minúscula y ordenadas; se comparan firmas.
public static class Ejercicio31
{
    public const string Titulo = "Anagramas";

    public static List<string> Anagramas(string palabra, IEnumerable<string> candidatas)
    {
        string clave = Firma(palabra);
        return candidatas
            .Where(c => !c.Equals(palabra, StringComparison.OrdinalIgnoreCase) && Firma(c) == clave)
            .ToList();
    }

    private static string Firma(string texto) =>
        string.Concat(texto.ToLowerInvariant().OrderBy(c => c));

    public static bool Comprobar() =>
        Anagramas("listen", new[] { "enlists", "google", "inlets", "banana", "silent", "Listen" })
            .SequenceEqual(new[] { "inlets", "silent" });
}
