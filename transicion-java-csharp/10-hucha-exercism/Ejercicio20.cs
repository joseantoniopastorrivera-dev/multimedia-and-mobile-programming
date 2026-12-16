// Ejercicio 20. Sucesión de Fibonacci.
// Enunciado: devuelve el n-ésimo término, con F(0) = 0 y F(1) = 1.
// Se avanza en iteración guardando solo los dos últimos términos, así no hace falta recursión.
public static class Ejercicio20
{
    public const string Titulo = "Sucesión de Fibonacci";

    public static long Fibonacci(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        long anterior = 0, actual = 1;
        for (int i = 0; i < n; i++)
            (anterior, actual) = (actual, anterior + actual);
        return anterior;
    }

    public static bool Comprobar() =>
        Fibonacci(0) == 0 && Fibonacci(1) == 1 && Fibonacci(10) == 55 && Fibonacci(50) == 12586269025;
}
