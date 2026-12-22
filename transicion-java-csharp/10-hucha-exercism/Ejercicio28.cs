// Ejercicio 28. Torres de Hanoi.
// Enunciado: mueve n discos de la torre origen a la destino, sin poner un disco grande sobre uno pequeño.
// La solución recursiva mueve n−1 discos a la auxiliar, pasa el mayor al destino y luego mueve los n−1 encima.
// Se generan 2ⁿ−1 movimientos, que la función guarda como texto "A->C".
public static class Ejercicio28
{
    public const string Titulo = "Torres de Hanoi";

    public static List<string> Movimientos(int discos, char origen = 'A', char auxiliar = 'B', char destino = 'C')
    {
        var pasos = new List<string>();
        Mover(discos, origen, auxiliar, destino, pasos);
        return pasos;
    }

    private static void Mover(int n, char origen, char auxiliar, char destino, List<string> pasos)
    {
        if (n == 0) return;
        Mover(n - 1, origen, destino, auxiliar, pasos);
        pasos.Add($"{origen}->{destino}");
        Mover(n - 1, auxiliar, origen, destino, pasos);
    }

    public static bool Comprobar() =>
        Movimientos(3).Count == 7
        && Movimientos(1).SequenceEqual(new[] { "A->C" })
        && Movimientos(10).Count == 1023;
}
