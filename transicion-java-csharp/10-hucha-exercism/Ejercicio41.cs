// Ejercicio 41. Cambio de monedas con el mínimo número de piezas.
// Enunciado: dada una cantidad y un conjunto de monedas, devuelve el menor número de monedas que suman esa cantidad,
// o −1 si es imposible. Cada importe se calcula a partir de importes menores ya resueltos (programación dinámica).
public static class Ejercicio41
{
    public const string Titulo = "Cambio de monedas";

    public static int MonedasMinimas(int[] monedas, int cantidad)
    {
        const int infinito = int.MaxValue;
        var minimo = new int[cantidad + 1];

        for (int i = 1; i <= cantidad; i++)
        {
            minimo[i] = infinito;
            foreach (int moneda in monedas)
                if (moneda <= i && minimo[i - moneda] != infinito)
                    minimo[i] = Math.Min(minimo[i], minimo[i - moneda] + 1);
        }
        return minimo[cantidad] == infinito ? -1 : minimo[cantidad];
    }

    public static bool Comprobar() =>
        MonedasMinimas(new[] { 1, 5, 10, 25 }, 63) == 6
        && MonedasMinimas(new[] { 2 }, 3) == -1
        && MonedasMinimas(new[] { 1, 2, 5 }, 0) == 0;
}
