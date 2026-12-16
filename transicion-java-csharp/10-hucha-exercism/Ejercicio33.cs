// Ejercicio 33. Matriz traspuesta.
// Enunciado: devuelve la matriz intercambiando filas por columnas. Si es de m×n, la traspuesta es n×m.
// La celda [f, c] de la original pasa a [c, f] de la traspuesta.
public static class Ejercicio33
{
    public const string Titulo = "Matriz traspuesta";

    public static int[,] Trasponer(int[,] m)
    {
        int filas = m.GetLength(0), columnas = m.GetLength(1);
        var t = new int[columnas, filas];
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < columnas; c++)
                t[c, f] = m[f, c];
        return t;
    }

    public static bool Comprobar()
    {
        var t = Trasponer(new[,] { { 1, 2, 3 }, { 4, 5, 6 } });
        return t.GetLength(0) == 3 && t.GetLength(1) == 2
            && t[0, 1] == 4 && t[2, 0] == 3 && t[2, 1] == 6;
    }
}
