// Ejercicio 16. Factores primos.
// Enunciado: descompone un número en la lista de sus factores primos, en orden creciente.
// Se divide por cada d mientras d·d no supere el número restante; lo que sobra es primo.
public static class Ejercicio16
{
    public const string Titulo = "Factores primos";

    public static List<int> FactoresPrimos(int n)
    {
        var factores = new List<int>();
        for (int d = 2; d * d <= n; d++)
        {
            while (n % d == 0)
            {
                factores.Add(d);
                n /= d;
            }
        }
        if (n > 1) factores.Add(n);
        return factores;
    }

    public static bool Comprobar() =>
        FactoresPrimos(60).SequenceEqual(new[] { 2, 2, 3, 5 })
        && FactoresPrimos(97).SequenceEqual(new[] { 97 })
        && FactoresPrimos(1).Count == 0;
}
