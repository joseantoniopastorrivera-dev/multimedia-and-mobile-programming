// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 20. Búsqueda de caminos con BFS.
// Enunciado: en un mapa de texto (S = salida, E = meta, # = muro, . = suelo) busca el camino más corto
// moviéndote en cuatro direcciones, con búsqueda en anchura (BFS):
//  - usa una Queue<(int Fila, int Col)> para los pendientes y un Dictionary para recordar de qué
//    casilla se llegó a cada una;
//  - reconstruye el camino desde la meta hacia atrás y dibújalo con *;
//  - devuelve null si no hay camino.
// BFS explora por capas (primero todo lo que está a 1 paso, luego a 2...), por eso el primer camino
// que encuentra es el más corto. Es la base de la navegación de los enemigos en un juego de casillas.

class Ejercicio20
{
    public const string Titulo = "BFS: camino más corto en un mapa de casillas";

    static readonly (int Fila, int Col)[] Direcciones = { (-1, 0), (1, 0), (0, -1), (0, 1) };

    static (int Fila, int Col) Buscar(string[] mapa, char letra)
    {
        for (int f = 0; f < mapa.Length; f++)
        {
            int c = mapa[f].IndexOf(letra);
            if (c >= 0)
            {
                return (f, c);
            }
        }
        throw new ArgumentException($"El mapa no tiene {letra}");
    }

    static List<(int Fila, int Col)>? BuscarCamino(string[] mapa)
    {
        var inicio = Buscar(mapa, 'S');
        var meta = Buscar(mapa, 'E');

        var pendientes = new Queue<(int Fila, int Col)>();
        // Para cada casilla visitada, la casilla desde la que se llegó. Sirve también de "visitadas"
        var vieneDe = new Dictionary<(int, int), (int, int)> { [inicio] = inicio };
        pendientes.Enqueue(inicio);

        while (pendientes.Count > 0)
        {
            var actual = pendientes.Dequeue();
            if (actual == meta)
            {
                // Reconstruimos de la meta al inicio y le damos la vuelta
                var camino = new List<(int Fila, int Col)> { actual };
                while (actual != inicio)
                {
                    actual = vieneDe[actual];
                    camino.Add(actual);
                }
                camino.Reverse();   // List.Reverse() le da la vuelta a la propia lista
                return camino;
            }

            foreach (var (df, dc) in Direcciones)
            {
                var vecino = (Fila: actual.Fila + df, Col: actual.Col + dc);
                bool dentro = vecino.Fila >= 0 && vecino.Fila < mapa.Length && vecino.Col >= 0 && vecino.Col < mapa[vecino.Fila].Length;
                if (dentro && mapa[vecino.Fila][vecino.Col] != '#' && !vieneDe.ContainsKey(vecino))
                {
                    vieneDe[vecino] = actual;
                    pendientes.Enqueue(vecino);
                }
            }
        }
        return null;    // Se acabaron las casillas alcanzables sin llegar a la meta
    }

    static string[] Dibujar(string[] mapa, List<(int Fila, int Col)> camino)
    {
        // string es inmutable: pasamos cada fila a char[] para poder cambiar casillas
        char[][] celdas = mapa.Select(fila => fila.ToCharArray()).ToArray();
        foreach (var (fila, col) in camino)
        {
            if (celdas[fila][col] == '.')
            {
                celdas[fila][col] = '*';
            }
        }
        return celdas.Select(fila => new string(fila)).ToArray();
    }

    public static void Ejecutar()
    {
        string[] mapa =
        {
            "S...#.....",
            ".##.#.###.",
            ".#..#...#.",
            ".#.###.#..",
            "...#...#.#",
            "#.##.###..",
            "......#..E",
        };

        var camino = BuscarCamino(mapa);
        MenuEjercicios.Comprobar(camino != null, "Hay camino de S a E");
        if (camino == null)
        {
            return;
        }

        foreach (string fila in Dibujar(mapa, camino))
        {
            Console.WriteLine("  " + fila);
        }
        Console.WriteLine($"Pasos: {camino.Count - 1}");

        MenuEjercicios.Comprobar(camino[0] == (0, 0) && camino[^1] == (6, 9), "El camino empieza en S y acaba en E");
        // 31 pasos, calculado aparte con otra implementación de BFS
        MenuEjercicios.Comprobar(camino.Count - 1 == 31, "El camino más corto tiene 31 pasos");

        bool valido = true;
        for (int i = 1; i < camino.Count; i++)
        {
            int distancia = Math.Abs(camino[i].Fila - camino[i - 1].Fila) + Math.Abs(camino[i].Col - camino[i - 1].Col);
            valido &= distancia == 1 && mapa[camino[i].Fila][camino[i].Col] != '#';
        }
        MenuEjercicios.Comprobar(valido, "Cada paso va a una casilla vecina y ninguna es muro");

        string[] cerrado = { "S#.", "##.", "..E" };
        MenuEjercicios.Comprobar(BuscarCamino(cerrado) == null, "Si los muros encierran la salida, devuelve null");
    }
}
