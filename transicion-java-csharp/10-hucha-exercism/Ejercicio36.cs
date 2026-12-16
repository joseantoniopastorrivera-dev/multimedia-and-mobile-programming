// Ejercicio 36. Raíz digital.
// Enunciado: suma los dígitos de un número y repite el proceso hasta obtener una sola cifra.
// Cada suma se calcula sacando el último dígito con % 10 y quitándolo con / 10.
public static class Ejercicio36
{
    public const string Titulo = "Raíz digital";

    public static int RaizDigital(long n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        while (n >= 10)
        {
            long suma = 0;
            for (long x = n; x > 0; x /= 10)
                suma += x % 10;
            n = suma;
        }
        return (int)n;
    }

    public static bool Comprobar() =>
        RaizDigital(16) == 7 && RaizDigital(942) == 6 && RaizDigital(0) == 0;
}
