// Ejercicio 40. Subsecuencia común más larga.
// Enunciado: longitud de la mayor secuencia de letras que aparece en ambos textos en el mismo orden, aunque no seguidas.
// Una tabla de programación dinámica guarda, para cada prefijo de a y b, la longitud de la mejor subsecuencia.
public static class Ejercicio40
{
    public const string Titulo = "Subsecuencia común más larga";

    public static int LongitudSubsecuencia(string a, string b)
    {
        var tabla = new int[a.Length + 1, b.Length + 1];
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
                tabla[i, j] = a[i - 1] == b[j - 1]
                    ? tabla[i - 1, j - 1] + 1
                    : Math.Max(tabla[i - 1, j], tabla[i, j - 1]);
        return tabla[a.Length, b.Length];
    }

    public static bool Comprobar() =>
        LongitudSubsecuencia("ABCBDAB", "BDCABA") == 4
        && LongitudSubsecuencia("abc", "") == 0
        && LongitudSubsecuencia("abc", "abc") == 3;
}
