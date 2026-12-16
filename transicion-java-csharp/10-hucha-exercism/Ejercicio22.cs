// Ejercicio 22. Mínimo común múltiplo.
// Enunciado: el menor número que es múltiplo de ambos. mcm(a, b) = |a·b| / mcd(a, b).
// Se divide antes de multiplicar para reducir el riesgo de desbordamiento, y el mcd se calcula en línea.
public static class Ejercicio22
{
    public const string Titulo = "Mínimo común múltiplo";

    public static long Mcm(int a, int b)
    {
        if (a == 0 || b == 0) return 0;

        long x = Math.Abs(a), y = Math.Abs(b);
        long p = x, q = y;
        while (q != 0)
            (p, q) = (q, p % q);
        return x / p * y;
    }

    public static bool Comprobar() =>
        Mcm(4, 6) == 12 && Mcm(21, 6) == 42 && Mcm(0, 5) == 0;
}
