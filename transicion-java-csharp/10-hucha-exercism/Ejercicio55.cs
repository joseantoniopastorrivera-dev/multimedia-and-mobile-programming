// Ejercicio 55. Suma de subconjuntos.
// Enunciado: decide si algún subconjunto de los números suma exactamente el objetivo.
// Un conjunto guarda todas las sumas alcanzables; cada número nuevo añade sus sumas a las ya conocidas.
// Se copian a una lista antes de añadir para no modificar el conjunto mientras se recorre.
public static class Ejercicio55
{
    public const string Titulo = "Suma de subconjuntos";

    public static bool HaySubconjuntoConSuma(int[] numeros, int objetivo)
    {
        var alcanzables = new HashSet<int> { 0 };
        foreach (int n in numeros)
            alcanzables.UnionWith(alcanzables.Select(s => s + n).ToList());
        return alcanzables.Contains(objetivo);
    }

    public static bool Comprobar() =>
        HaySubconjuntoConSuma(new[] { 3, 34, 4, 12, 5, 2 }, 9)
        && !HaySubconjuntoConSuma(new[] { 3, 34, 4, 12, 5, 2 }, 30);
}
