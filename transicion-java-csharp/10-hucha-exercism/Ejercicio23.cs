// Ejercicio 23. Criba de Eratóstenes.
// Enunciado: devuelve todos los primos menores o iguales que un límite.
// Se marca como compuesto cada múltiplo de un primo, empezando en su cuadrado, porque los anteriores ya están marcados.
public static class Ejercicio23
{
    public const string Titulo = "Criba de Eratóstenes";

    public static List<int> Primos(int limite)
    {
        var primos = new List<int>();
        if (limite < 2) return primos;

        bool[] compuesto = new bool[limite + 1];
        for (int i = 2; i <= limite; i++)
        {
            if (compuesto[i]) continue;
            primos.Add(i);
            for (long j = (long)i * i; j <= limite; j += i)
                compuesto[j] = true;
        }
        return primos;
    }

    public static bool Comprobar() =>
        Primos(10).SequenceEqual(new[] { 2, 3, 5, 7 }) && Primos(1).Count == 0 && Primos(30).Count == 10;
}
