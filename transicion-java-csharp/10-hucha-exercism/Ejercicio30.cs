// Ejercicio 30. Sucesión de Collatz.
// Enunciado: si el número es par se divide entre 2; si es impar se multiplica por 3 y se suma 1.
// Cuenta los pasos hasta llegar a 1. Se usa long porque el valor intermedio puede crecer.
public static class Ejercicio30
{
    public const string Titulo = "Sucesión de Collatz";

    public static int PasosCollatz(int n)
    {
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));

        int pasos = 0;
        long x = n;
        while (x != 1)
        {
            x = x % 2 == 0 ? x / 2 : 3 * x + 1;
            pasos++;
        }
        return pasos;
    }

    public static bool Comprobar() =>
        PasosCollatz(1) == 0 && PasosCollatz(12) == 9 && PasosCollatz(1000000) == 152;
}
