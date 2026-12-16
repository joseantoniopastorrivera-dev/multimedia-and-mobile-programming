// Ejercicio 10. Suma de múltiplos.
// Enunciado: suma los números distintos que son múltiplos de alguno de los factores,
// estrictamente menores que el límite. Un HashSet evita contar dos veces un mismo múltiplo.
// Un factor 0 o negativo se ignora, porque no genera múltiplos útiles.
public static class Ejercicio10
{
    public const string Titulo = "Suma de múltiplos";

    public static long SumaMultiplos(IEnumerable<int> factores, int limite)
    {
        var multiplos = new HashSet<long>();
        foreach (int f in factores)
        {
            if (f <= 0) continue;
            for (long m = f; m < limite; m += f) multiplos.Add(m);
        }
        return multiplos.Sum();
    }

    public static bool Comprobar() =>
        SumaMultiplos(new[] { 3, 5 }, 1000) == 233168
        && SumaMultiplos(new[] { 3, 5 }, 10) == 23
        && SumaMultiplos(new[] { 4, 6 }, 15) == 30;
}
