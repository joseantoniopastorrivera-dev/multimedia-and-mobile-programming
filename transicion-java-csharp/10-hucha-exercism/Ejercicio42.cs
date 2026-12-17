// Ejercicio 42. Laberinto: camino más corto.
// Enunciado: en un mapa con 'S' (inicio), 'E' (salida), '#' (muro) y '.' (libre), devuelve el número mínimo de pasos
// de S a E moviéndose en cuatro direcciones, o −1 si no hay camino.
// Búsqueda en anchura: una cola explora por capas, así que el primer llegada a E es la distancia mínima.
public static class Ejercicio42
{
    public const string Titulo = "Laberinto: camino más corto";

    public static int CaminoMinimo(string[] mapa)
    {
        int filas = mapa.Length, columnas = mapa[0].Length;
        (int f, int c) inicio = default, fin = default;
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < columnas; c++)
            {
                if (mapa[f][c] == 'S') inicio = (f, c);
                if (mapa[f][c] == 'E') fin = (f, c);
            }

        var distancia = new int[filas, columnas];
        for (int f = 0; f < filas; f++)
            for (int c = 0; c < columnas; c++)
                distancia[f, c] = -1;

        var cola = new Queue<(int f, int c)>();
        distancia[inicio.f, inicio.c] = 0;
        cola.Enqueue(inicio);

        int[] df = { 1, -1, 0, 0 }, dc = { 0, 0, 1, -1 };
        while (cola.Count > 0)
        {
            var (f, c) = cola.Dequeue();
            if ((f, c) == fin) return distancia[f, c];

            for (int k = 0; k < 4; k++)
            {
                int nf = f + df[k], nc = c + dc[k];
                if (nf < 0 || nc < 0 || nf >= filas || nc >= columnas) continue;
                if (mapa[nf][nc] == '#' || distancia[nf, nc] != -1) continue;

                distancia[nf, nc] = distancia[f, c] + 1;
                cola.Enqueue((nf, nc));
            }
        }
        return -1;
    }

    public static bool Comprobar() =>
        CaminoMinimo(new[] { "S..", ".#.", "..E" }) == 4 && CaminoMinimo(new[] { "S#E" }) == -1;
}
