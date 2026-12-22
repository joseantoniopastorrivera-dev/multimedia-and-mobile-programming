// Ejercicio 15. Números perfectos.
// Enunciado: clasifica n según la suma de sus divisores propios (menores que n):
// igual a n es "Perfect", mayor es "Abundant" y menor es "Deficient".
// Un bucle hasta n/2 basta, porque ningún divisor propio mayor que n/2 existe.
public static class Ejercicio15
{
    public const string Titulo = "Números perfectos";

    public static string Clasificar(int n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));

        int suma = 0;
        for (int d = 1; d <= n / 2; d++)
            if (n % d == 0) suma += d;

        if (suma == n) return "Perfect";
        return suma > n ? "Abundant" : "Deficient";
    }

    public static bool Comprobar() =>
        Clasificar(6) == "Perfect"
        && Clasificar(8) == "Deficient"
        && Clasificar(12) == "Abundant"
        && Clasificar(28) == "Perfect";
}
