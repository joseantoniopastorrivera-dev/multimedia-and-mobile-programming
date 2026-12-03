// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 18. LINQ avanzado: agrupar, unir y clasificar.
// Enunciado: con el historial de partidas de varios jugadores obtén:
//  - un ranking por jugador con su número de partidas, su mejor puntuación y su media, ordenado por
//    mejor puntuación y, en caso de empate, por nombre (GroupBy, Select, OrderByDescending, ThenBy);
//  - los puntos totales por juego, escritos con la sintaxis de consulta (from ... group ... select);
//  - la mejor partida de cada juego en un diccionario (ToDictionary y MaxBy);
//  - los puntos por país, uniendo las partidas con la tabla de jugadores (Join).
// Es lo mismo que GROUP BY y JOIN en SQL, pero sobre listas en memoria.

class Ejercicio18
{
    public const string Titulo = "LINQ avanzado: ranking con GroupBy, Join y sintaxis de consulta";

    record Partida(string Jugador, string Juego, int Puntos);
    record Jugador(string Nombre, string Pais);

    public static void Ejecutar()
    {
        var partidas = new List<Partida>
        {
            new("Ana", "Tetris", 1200), new("Ana", "Snake", 300), new("Ana", "Tetris", 1500),
            new("Luis", "Tetris", 900), new("Luis", "Snake", 700), new("Sara", "Snake", 650),
            new("Sara", "Tetris", 1500), new("Hugo", "Pong", 50), new("Hugo", "Snake", 200),
            new("Luis", "Pong", 80),
        };
        var jugadores = new List<Jugador> { new("Ana", "ES"), new("Luis", "ES"), new("Sara", "MX"), new("Hugo", "AR") };

        // 1. Ranking: cada grupo g tiene una Key (el jugador) y sus partidas
        var ranking = partidas
            .GroupBy(p => p.Jugador)
            .Select(g => new { Jugador = g.Key, Partidas = g.Count(), Mejor = g.Max(p => p.Puntos), Media = g.Average(p => p.Puntos) })
            .OrderByDescending(r => r.Mejor)
            .ThenBy(r => r.Jugador)
            .ToList();
        foreach (var r in ranking)
        {
            Console.WriteLine($"  {r.Jugador,-5} partidas {r.Partidas}  mejor {r.Mejor,5}  media {r.Media,7:F1}");
        }
        MenuEjercicios.Comprobar(string.Join(",", ranking.Select(r => r.Jugador)) == "Ana,Sara,Luis,Hugo", "Ranking por mejor puntuación con desempate por nombre");
        MenuEjercicios.Comprobar(ranking[0].Partidas == 3 && ranking[0].Media == 1000 && ranking[1].Media == 1075, "Partidas y media de Ana y Sara");

        // 2. Sintaxis de consulta: se parece a SQL y el compilador la traduce a los mismos métodos
        var porJuego =
            from p in partidas
            group p by p.Juego into g
            orderby g.Key
            select new { Juego = g.Key, Total = g.Sum(p => p.Puntos) };
        MenuEjercicios.Comprobar(string.Join(",", porJuego.Select(j => $"{j.Juego}={j.Total}")) == "Pong=130,Snake=1850,Tetris=5100", "Puntos totales por juego");

        // 3. Diccionario juego -> mejor partida. MaxBy se queda con la primera si hay empate
        Dictionary<string, Partida> mejores = partidas
            .GroupBy(p => p.Juego)
            .ToDictionary(g => g.Key, g => g.MaxBy(p => p.Puntos)!);
        MenuEjercicios.Comprobar(mejores["Tetris"].Jugador == "Ana" && mejores["Snake"].Jugador == "Luis" && mejores["Pong"].Puntos == 80, "Mejor partida de cada juego");

        // 4. Join: une cada partida con su jugador por el nombre, como un INNER JOIN
        var porPais = partidas
            .Join(jugadores, p => p.Jugador, j => j.Nombre, (p, j) => new { j.Pais, p.Puntos })
            .GroupBy(x => x.Pais)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Puntos));
        MenuEjercicios.Comprobar(porPais["ES"] == 4680 && porPais["MX"] == 2150 && porPais["AR"] == 250, "Puntos por país con Join");
        MenuEjercicios.Comprobar(porPais.Values.Sum() == partidas.Sum(p => p.Puntos), "La suma por países coincide con el total de puntos");
    }
}
