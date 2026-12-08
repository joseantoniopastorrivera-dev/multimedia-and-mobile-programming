// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 6. Dijkstra con PriorityQueue<TElement, TPriority>.
// Enunciado: en un mapa con terrenos de distinto coste (. llano = 1, ~ pantano = 3, ^ montaña = 6,
// # muro = no se puede pasar), calcula el coste mínimo para ir de la esquina superior izquierda
// a la inferior derecha moviéndote en cuatro direcciones. Entrar en una casilla cuesta su terreno.
//  - Usa una PriorityQueue<(int, int), int>: sale siempre la casilla con menor coste acumulado.
//  - Compara el resultado con un método lento que repite "relajar" todas las casillas hasta que
//    nada cambie (Bellman-Ford), para comprobar que Dijkstra no se equivoca.
// El BFS del ejercicio 20 de 04 vale cuando todos los pasos cuestan lo mismo; con costes distintos
// hace falta Dijkstra. PriorityQueue existe desde .NET 6 y equivale a PriorityQueue de Java.

class Ejercicio6
{
    public const string Titulo = "PriorityQueue: Dijkstra en un mapa con terrenos";

    static readonly (int Fila, int Col)[] Direcciones = { (-1, 0), (1, 0), (0, -1), (0, 1) };

    // Una expresión switch convierte el terreno en su coste; -1 marca lo que no se puede pisar
    static int Coste(char terreno) => terreno switch
    {
        '.' => 1,
        '~' => 3,
        '^' => 6,
        _ => -1,
    };

    static bool Dentro(string[] mapa, int f, int c) => f >= 0 && f < mapa.Length && c >= 0 && c < mapa[f].Length;

    static int Dijkstra(string[] mapa)
    {
        int filas = mapa.Length, columnas = mapa[0].Length;
        var mejor = new int[filas, columnas];
        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                mejor[f, c] = int.MaxValue;
            }
        }

        var cola = new PriorityQueue<(int Fila, int Col), int>();
        mejor[0, 0] = 0;
        cola.Enqueue((0, 0), 0);

        // TryDequeue saca el elemento y también su prioridad
        while (cola.TryDequeue(out var casilla, out int costeHastaAqui))
        {
            // PriorityQueue no permite bajar la prioridad de un elemento: metemos duplicados y
            // descartamos aquí los que ya tienen un camino mejor
            if (costeHastaAqui > mejor[casilla.Fila, casilla.Col])
            {
                continue;
            }
            if (casilla == (filas - 1, columnas - 1))
            {
                return costeHastaAqui;
            }

            foreach (var (df, dc) in Direcciones)
            {
                int f = casilla.Fila + df, c = casilla.Col + dc;
                if (!Dentro(mapa, f, c) || Coste(mapa[f][c]) < 0)
                {
                    continue;
                }
                int nuevo = costeHastaAqui + Coste(mapa[f][c]);
                if (nuevo < mejor[f, c])
                {
                    mejor[f, c] = nuevo;
                    cola.Enqueue((f, c), nuevo);
                }
            }
        }
        return -1;  // La meta no es alcanzable
    }

    // Versión lenta pero muy simple, solo para comprobar la rápida
    static int BellmanFord(string[] mapa)
    {
        int filas = mapa.Length, columnas = mapa[0].Length;
        const int Infinito = int.MaxValue / 2;     // La mitad, para que Infinito + coste no se desborde
        var coste = new int[filas, columnas];
        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                coste[f, c] = Infinito;
            }
        }
        coste[0, 0] = 0;

        bool cambiado = true;
        while (cambiado)
        {
            cambiado = false;
            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    if (Coste(mapa[f][c]) < 0 || (f == 0 && c == 0))
                    {
                        continue;
                    }
                    foreach (var (df, dc) in Direcciones)
                    {
                        int vf = f + df, vc = c + dc;
                        if (Dentro(mapa, vf, vc) && coste[vf, vc] + Coste(mapa[f][c]) < coste[f, c])
                        {
                            coste[f, c] = coste[vf, vc] + Coste(mapa[f][c]);
                            cambiado = true;
                        }
                    }
                }
            }
        }
        return coste[filas - 1, columnas - 1] >= Infinito ? -1 : coste[filas - 1, columnas - 1];
    }

    public static void Ejecutar()
    {
        string[] mapa =
        {
            "..~~^^..",
            ".#~~^^#.",
            ".#....#.",
            ".####.#~",
            "...^^.~~",
            "^^.^^...",
        };
        foreach (string fila in mapa)
        {
            Console.WriteLine("  " + fila);
        }

        int rapido = Dijkstra(mapa);
        int lento = BellmanFord(mapa);
        Console.WriteLine($"Coste mínimo: {rapido}");

        MenuEjercicios.Comprobar(rapido > 0, "Existe un camino hasta la meta");
        MenuEjercicios.Comprobar(rapido == lento, "Dijkstra da el mismo coste que Bellman-Ford");

        string[] llano = { "....", "....", "...." };
        // En llano el coste es el número de pasos: 3 a la derecha y 2 hacia abajo
        MenuEjercicios.Comprobar(Dijkstra(llano) == 5, "En un mapa llano de 3x4 el coste es 5 pasos");

        string[] rodeo = { ".^.", "...", };
        // Mejor bajar y rodear (1 + 1 + 1 = 3) que cruzar la montaña (6 + 1 + 1 = 8)
        MenuEjercicios.Comprobar(Dijkstra(rodeo) == 3, "Rodea la montaña si sale más barato");

        string[] cerrado = { ".#", "#." };
        MenuEjercicios.Comprobar(Dijkstra(cerrado) == -1 && BellmanFord(cerrado) == -1, "Sin camino, los dos métodos devuelven -1");
    }
}
