// Ejercicio 49. Palabras más frecuentes.
// Enunciado: devuelve las n palabras que más veces aparecen, de mayor a menor frecuencia.
// Si dos empatan, se ordenan alfabéticamente. LINQ agrupa, ordena y toma las primeras.
public static class Ejercicio49
{
    public const string Titulo = "Palabras más frecuentes";

    public static IReadOnlyList<string> MasFrecuentes(string texto, int n)
    {
        return texto.ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(p => p)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .Take(n)
            .Select(g => g.Key)
            .ToList();
    }

    public static bool Comprobar() =>
        MasFrecuentes("sí sí no, no, no tal", 2).SequenceEqual(new[] { "no", "sí" });
}
