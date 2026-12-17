// Ejercicio 56. Juego de la vida: siguiente generación.
// Enunciado: una célula viva con 2 o 3 vecinos sobrevive; una muerta con exactamente 3 nace; el resto muere.
// Se cuentan los vecinos de cada celda en el tablero actual y el resultado se escribe en otro tablero,
// para que todas las celdas cambien a la vez.
public static class Ejercicio56
{
    public const string Titulo = "Juego de la vida: siguiente generación";

    public static bool[,] Siguiente(bool[,] tablero)
    {
        int filas = tablero.GetLength(0), columnas = tablero.GetLength(1);
        var nuevo = new bool[filas, columnas];
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < columnas; c++)
            {
                int vecinos = ContarVecinos(tablero, f, c);
                nuevo[f, c] = tablero[f, c] ? (vecinos == 2 || vecinos == 3) : vecinos == 3;
            }
        return nuevo;
    }

    private static int ContarVecinos(bool[,] t, int f, int c)
    {
        int cuenta = 0;
        for (int df = -1; df <= 1; df++)
            for (int dc = -1; dc <= 1; dc++)
            {
                if (df == 0 && dc == 0) continue;
                int nf = f + df, nc = c + dc;
                if (nf >= 0 && nf < t.GetLength(0) && nc >= 0 && nc < t.GetLength(1) && t[nf, nc])
                    cuenta++;
            }
        return cuenta;
    }

    public static bool Comprobar()
    {
        var t = new bool[3, 3];
        t[0, 1] = t[1, 1] = t[2, 1] = true;
        var s = Siguiente(t);
        return s[1, 0] && s[1, 1] && s[1, 2] && !s[0, 1] && !s[2, 1];
    }
}
