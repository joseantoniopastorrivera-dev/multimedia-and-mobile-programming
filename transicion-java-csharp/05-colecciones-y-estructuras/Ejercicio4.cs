// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 4. Tabla de récords con SortedDictionary y SortedSet.
// Enunciado: guarda las puntuaciones de un juego arcade de forma que siempre estén ordenadas
// de mayor a menor:
//  - SortedDictionary<int, List<string>>: puntuación -> jugadores que la han conseguido (puede haber empates);
//  - un comparador propio para ordenar al revés (de mayor a menor);
//  - Top(n) devuelve los n primeros puestos; los empatados comparten puesto;
//  - SortedSet<string> con los nombres, para listarlos en orden alfabético sin repetir.
// SortedDictionary es como TreeMap de Java: un árbol que mantiene las claves ordenadas al insertar.

class Ejercicio4
{
    public const string Titulo = "SortedDictionary y SortedSet: tabla de récords";

    class TablaRecords
    {
        // Comparer<int>.Create convierte una lambda en un IComparer<int>. b.CompareTo(a) invierte el orden
        readonly SortedDictionary<int, List<string>> porPuntos = new(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        public SortedSet<string> Jugadores { get; } = new(StringComparer.Ordinal);

        public void Registrar(string jugador, int puntos)
        {
            // TryGetValue evita buscar dos veces (una con ContainsKey y otra con el indexador)
            if (!porPuntos.TryGetValue(puntos, out List<string>? lista))
            {
                lista = new List<string>();
                porPuntos[puntos] = lista;
            }
            lista.Add(jugador);
            Jugadores.Add(jugador);
        }

        // Devuelve (puesto, puntos, nombres) de los n primeros puestos
        public List<(int Puesto, int Puntos, string Nombres)> Top(int n)
        {
            var resultado = new List<(int, int, string)>();
            int puesto = 1;
            // Recorrer un SortedDictionary da los pares ya ordenados por clave
            foreach (var (puntos, nombres) in porPuntos)
            {
                if (puesto > n)
                {
                    break;
                }
                resultado.Add((puesto, puntos, string.Join(" y ", nombres)));
                puesto += nombres.Count;    // Tras un empate de dos, el siguiente puesto salta uno
            }
            return resultado;
        }

        public int Mejor => porPuntos.Keys.First();
    }

    public static void Ejecutar()
    {
        var tabla = new TablaRecords();
        tabla.Registrar("ZOE", 1200);
        tabla.Registrar("MAX", 3400);
        tabla.Registrar("ANA", 2100);
        tabla.Registrar("LEO", 3400);
        tabla.Registrar("ANA", 900);
        tabla.Registrar("BOB", 2100);

        var top = tabla.Top(3);
        foreach (var (puesto, puntos, nombres) in top)
        {
            Console.WriteLine($"  {puesto}º  {puntos,5}  {nombres}");
        }

        MenuEjercicios.Comprobar(tabla.Mejor == 3400, "La mejor puntuación es 3400");
        MenuEjercicios.Comprobar(top[0] == (1, 3400, "MAX y LEO"), "MAX y LEO comparten el primer puesto");
        MenuEjercicios.Comprobar(top[1] == (3, 2100, "ANA y BOB"), "Tras el empate, el siguiente es el puesto 3");
        MenuEjercicios.Comprobar(top.Count == 2, "Top(3) se queda en 2 grupos porque el siguiente sería el puesto 5");
        MenuEjercicios.Comprobar(tabla.Top(5).Count == 3, "Top(5) incluye a ZOE en el puesto 5");
        MenuEjercicios.Comprobar(string.Join(",", tabla.Jugadores) == "ANA,BOB,LEO,MAX,ZOE", "SortedSet da los nombres sin repetir y en orden alfabético");
    }
}
