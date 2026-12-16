// Ejercicio 27. Matriz en espiral.
// Enunciado: rellena una matriz n×n con 1..n² siguiendo una espiral desde la esquina superior izquierda.
// Cuatro límites (arriba, abajo, izquierda, derecha) se van cerrando tras recorrer cada lado.
public static class Ejercicio27
{
    public const string Titulo = "Matriz en espiral";

    public static int[,] Espiral(int n)
    {
        var m = new int[n, n];
        int arriba = 0, abajo = n - 1, izquierda = 0, derecha = n - 1, valor = 1;

        while (arriba <= abajo && izquierda <= derecha)
        {
            for (int c = izquierda; c <= derecha; c++) m[arriba, c] = valor++;
            arriba++;

            for (int r = arriba; r <= abajo; r++) m[r, derecha] = valor++;
            derecha--;

            if (arriba <= abajo)
            {
                for (int c = derecha; c >= izquierda; c--) m[abajo, c] = valor++;
                abajo--;
            }

            if (izquierda <= derecha)
            {
                for (int r = abajo; r >= arriba; r--) m[r, izquierda] = valor++;
                izquierda++;
            }
        }
        return m;
    }

    public static bool Comprobar()
    {
        var e = Espiral(3);
        return e[0, 0] == 1 && e[0, 1] == 2 && e[0, 2] == 3
            && e[1, 2] == 4 && e[2, 2] == 5 && e[2, 1] == 6 && e[2, 0] == 7
            && e[1, 0] == 8 && e[1, 1] == 9;
    }
}
