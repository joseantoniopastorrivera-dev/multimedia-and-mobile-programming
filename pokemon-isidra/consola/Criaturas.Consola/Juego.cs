using Criaturas.Core;

namespace Criaturas.Consola;

public class Juego(Random azar)
{
    private const double ProbabilidadEncuentro = 0.2;

    // '#' muro, '.' camino, '"' hierba alta, 'C' centro de curación.
    // Raw string con 7 comillas porque dentro hay filas de hasta 6 comillas seguidas.
    private static readonly string[] Mapa = """""""
        ################
        #C.....""""""..#
        #......""""""..#
        #..##..""""""..#
        #..##..........#
        #""""......##..#
        #""""..........#
        ################
        """"""".Split('\n', StringSplitOptions.TrimEntries);

    private readonly Jugador jugador = new();
    private int x = 2, y = 1;
    private string aviso = "";   // se muestra debajo del mapa; si se imprimiera antes, Console.Clear lo borraría

    public void Jugar()
    {
        Console.WriteLine("=== POKÉMON ISIDRA ===");
        if (!ElegirInicial()) return;

        while (true)
        {
            Dibujar();
            Console.Write("Mover (w/a/s/d, se pueden encadenar), e = equipo, q = salir: ");
            string? linea = Console.ReadLine();
            if (linea == null || linea.Trim() == "q") return;   // null = fin de la entrada
            if (linea.Trim() == "e") { MostrarEquipo(); continue; }

            foreach (char paso in linea)
            {
                if (char.IsWhiteSpace(paso)) continue;
                if ("wasd".IndexOf(paso) < 0) { aviso = $"'{paso}' no es un movimiento: usa w, a, s o d."; break; }
                if (!Mover(paso)) { aviso = "Hay un muro."; break; }
                if (Mapa[y][x] == 'C') { Curar(); aviso = "Tu equipo se ha recuperado por completo."; }
                if (Mapa[y][x] == '"' && azar.NextDouble() < ProbabilidadEncuentro)
                {
                    if (!Combatir()) return;
                    break;   // tras un combate se descartan los pasos que quedaban
                }
            }
        }
    }

    private bool ElegirInicial()
    {
        Console.WriteLine("Elige tu criatura inicial:");
        for (int i = 0; i < Catalogo.Iniciales.Length; i++)
        {
            Especie e = Catalogo.Iniciales[i];
            Console.WriteLine($"  {i + 1}) {e.Nombre} ({e.Tipo})");
        }
        int opcion = LeerOpcion(Catalogo.Iniciales.Length);
        if (opcion < 0) return false;

        jugador.Equipo.Add(new Criatura(Catalogo.Iniciales[opcion], 5));
        Console.WriteLine($"¡{jugador.Equipo[0].Nombre} se une a ti!");
        return true;
    }

    private bool Mover(char tecla)
    {
        (int nx, int ny) = tecla switch
        {
            'w' => (x, y - 1),
            's' => (x, y + 1),
            'a' => (x - 1, y),
            _ => (x + 1, y)   // 'd': Jugar ya ha descartado cualquier otra tecla
        };
        if (Mapa[ny][nx] == '#') return false;
        (x, y) = (nx, ny);
        return true;
    }

    // Devuelve false si se acaba la entrada en mitad del combate.
    private bool Combatir()
    {
        Especie especie = Catalogo.Salvajes[azar.Next(Catalogo.Salvajes.Length)];
        var combate = new Combate(jugador, new Criatura(especie, azar.Next(3, 6)), azar);
        Console.WriteLine($"\n¡Un {especie.Nombre} salvaje aparece en la hierba!");

        while (combate.Estado == EstadoCombate.EnCurso)
        {
            Console.WriteLine($"\n  Salvaje: {combate.Salvaje}  {Barra(combate.Salvaje)}");
            Console.WriteLine($"  Tuyo:    {combate.Activa}  {Barra(combate.Activa)}");
            Console.WriteLine("  1) Luchar  2) Cápsula  3) Huir");

            List<string> log;
            switch (LeerOpcion(3))
            {
                case 0:
                    Ataque[] ataques = combate.Activa.Especie.Ataques;
                    for (int i = 0; i < ataques.Length; i++)
                        Console.WriteLine($"    {i + 1}) {ataques[i].Nombre} ({ataques[i].Tipo}, {ataques[i].Potencia})");
                    int ataque = LeerOpcion(ataques.Length);
                    if (ataque < 0) return false;
                    log = combate.UsarAtaque(ataque);
                    break;
                case 1: log = combate.LanzarCapsula(); break;
                case 2: log = combate.Huir(); break;
                default: return false;
            }
            log.ForEach(m => Console.WriteLine("  > " + m));
        }

        if (combate.Estado == EstadoCombate.Victoria) Console.WriteLine("¡Has ganado el combate!");
        if (combate.Estado == EstadoCombate.Derrota)
        {
            Console.WriteLine("Todo tu equipo está debilitado... Te despiertas en el centro, con el equipo curado.");
            (x, y) = (2, 1);
            Curar();
        }
        Pausa();
        return true;
    }

    private void Curar() => jugador.Equipo.ForEach(c => c.Curar());

    private void Dibujar()
    {
        if (!Console.IsOutputRedirected) Console.Clear();   // Clear falla si la salida va a un fichero o tubería
        Console.WriteLine();
        for (int fila = 0; fila < Mapa.Length; fila++)
        {
            char[] celdas = Mapa[fila].ToCharArray();
            if (fila == y) celdas[x] = '@';
            Console.WriteLine("  " + new string(celdas));
        }
        if (aviso != "") Console.WriteLine("  " + aviso);
        aviso = "";
    }

    private void MostrarEquipo()
    {
        Console.WriteLine("Tu equipo:");
        jugador.Equipo.ForEach(c => Console.WriteLine($"  {c}  {Barra(c)}"));
        Pausa();
    }

    private static string Barra(Criatura c)
    {
        int llenos = (int)Math.Ceiling(10.0 * c.Vida / c.VidaMax);
        return "[" + new string('█', llenos) + new string('·', 10 - llenos) + "]";
    }

    // Lee un número de 1 a max y lo devuelve de 0 a max-1; -1 si se acaba la entrada.
    private static int LeerOpcion(int max)
    {
        while (true)
        {
            Console.Write("> ");
            string? linea = Console.ReadLine();
            if (linea == null) return -1;
            if (int.TryParse(linea, out int n) && n >= 1 && n <= max) return n - 1;
            Console.WriteLine($"Escribe un número del 1 al {max}.");
        }
    }

    private static void Pausa()
    {
        Console.Write("(Enter para seguir) ");
        Console.ReadLine();
    }
}
