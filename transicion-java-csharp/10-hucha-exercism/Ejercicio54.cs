// Ejercicio 54. Mezcla de listas ordenadas.
// Enunciado: combina dos listas ya ordenadas en una sola, también ordenada.
// Dos índices avanzan por cada lista y se toma siempre el menor; al final se copian los restos.
public static class Ejercicio54
{
    public const string Titulo = "Mezcla de listas ordenadas";

    public static List<int> Mezclar(IReadOnlyList<int> a, IReadOnlyList<int> b)
    {
        var resultado = new List<int>(a.Count + b.Count);
        int i = 0, j = 0;
        while (i < a.Count && j < b.Count)
            resultado.Add(a[i] <= b[j] ? a[i++] : b[j++]);
        while (i < a.Count) resultado.Add(a[i++]);
        while (j < b.Count) resultado.Add(b[j++]);
        return resultado;
    }

    public static bool Comprobar() =>
        Mezclar(new[] { 1, 4, 7 }, new[] { 2, 3, 8, 9 }).SequenceEqual(new[] { 1, 2, 3, 4, 7, 8, 9 });
}
