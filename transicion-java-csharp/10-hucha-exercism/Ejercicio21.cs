// Ejercicio 21. Máximo común divisor.
// Enunciado: el mayor número que divide a ambos. Algoritmo de Euclides: mcd(a, b) = mcd(b, a mod b).
// Los valores absolutos evitan resultados negativos y la tupla hace el intercambio sin variable temporal.
public static class Ejercicio21
{
    public const string Titulo = "Máximo común divisor";

    public static int Mcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }

    public static bool Comprobar() =>
        Mcd(54, 24) == 6 && Mcd(17, 5) == 1 && Mcd(0, 9) == 9;
}
