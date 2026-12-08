// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 2. Turnos de combate con Queue<T>.
// Enunciado: tres héroes y dos monstruos combaten por turnos. El orden inicial es por velocidad
// (de mayor a menor) y se guarda en una Queue<Luchador>. En cada turno:
//  - se saca el primero de la cola (Dequeue);
//  - ataca al rival vivo con menos vida (si empatan, al primero de la lista);
//  - si sigue vivo, vuelve al final de la cola (Enqueue). Los caídos ya no vuelven.
// El combate acaba cuando un bando se queda sin luchadores. Devuelve el bando ganador y el número de turnos.
// Queue<T> es FIFO: el primero en entrar es el primero en salir, como una cola de turnos.

class Ejercicio2
{
    public const string Titulo = "Queue<T>: turnos de un combate por velocidad";

    class Luchador
    {
        public required string Nombre { get; init; }
        public required bool EsHeroe { get; init; }
        public required int Velocidad { get; init; }
        public required int Ataque { get; init; }
        public int Vida { get; set; }
        public bool Vivo => Vida > 0;
    }

    static (string Ganador, int Turnos, List<string> Registro) Combatir(List<Luchador> luchadores)
    {
        // OrderByDescending ordena de mayor a menor; la cola se crea a partir de la secuencia ordenada
        var cola = new Queue<Luchador>(luchadores.OrderByDescending(l => l.Velocidad));
        var registro = new List<string>();
        int turnos = 0;

        while (luchadores.Any(l => l.EsHeroe && l.Vivo) && luchadores.Any(l => !l.EsHeroe && l.Vivo))
        {
            Luchador atacante = cola.Dequeue();
            turnos++;

            // MinBy devuelve el elemento con la clave más pequeña (el primero si hay empate)
            Luchador objetivo = luchadores.Where(l => l.EsHeroe != atacante.EsHeroe && l.Vivo).MinBy(l => l.Vida)!;
            objetivo.Vida = Math.Max(0, objetivo.Vida - atacante.Ataque);
            registro.Add($"{atacante.Nombre} -> {objetivo.Nombre} ({objetivo.Vida})");

            if (atacante.Vivo)
            {
                cola.Enqueue(atacante);
            }

            // Quitamos de la cola a los que han caído en este turno. Queue no tiene Remove:
            // se reconstruye con los vivos, que conservan su orden
            cola = new Queue<Luchador>(cola.Where(l => l.Vivo));
        }

        string ganador = luchadores.Any(l => l.EsHeroe && l.Vivo) ? "Héroes" : "Monstruos";
        return (ganador, turnos, registro);
    }

    public static void Ejecutar()
    {
        var luchadores = new List<Luchador>
        {
            new() { Nombre = "Arquera", EsHeroe = true, Velocidad = 9, Ataque = 4, Vida = 12 },
            new() { Nombre = "Caballero", EsHeroe = true, Velocidad = 3, Ataque = 6, Vida = 20 },
            new() { Nombre = "Maga", EsHeroe = true, Velocidad = 6, Ataque = 7, Vida = 8 },
            new() { Nombre = "Orco", EsHeroe = false, Velocidad = 5, Ataque = 8, Vida = 18 },
            new() { Nombre = "Lobo", EsHeroe = false, Velocidad = 8, Ataque = 5, Vida = 10 },
        };

        var (ganador, turnos, registro) = Combatir(luchadores);
        foreach (string linea in registro)
        {
            Console.WriteLine("  " + linea);
        }
        Console.WriteLine($"Ganan los {ganador} en {turnos} turnos");

        MenuEjercicios.Comprobar(registro[0].StartsWith("Arquera"), "Empieza el más rápido (Arquera, velocidad 9)");
        MenuEjercicios.Comprobar(registro[1].StartsWith("Lobo"), "Le sigue el segundo más rápido (Lobo, velocidad 8)");
        // Resultado calculado a mano siguiendo las reglas del enunciado
        MenuEjercicios.Comprobar(ganador == "Héroes" && turnos == 9, "Ganan los héroes en 9 turnos");
        MenuEjercicios.Comprobar(luchadores.Where(l => !l.EsHeroe).All(l => l.Vida == 0), "Los dos monstruos acaban con vida 0");
        MenuEjercicios.Comprobar(luchadores.Single(l => l.Nombre == "Maga").Vida == 0, "La Maga cae en el combate");

        var duelo = new List<Luchador>
        {
            new() { Nombre = "Escudero", EsHeroe = true, Velocidad = 1, Ataque = 1, Vida = 3 },
            new() { Nombre = "Dragón", EsHeroe = false, Velocidad = 2, Ataque = 10, Vida = 50 },
        };
        var (ganadorDuelo, turnosDuelo, _) = Combatir(duelo);
        MenuEjercicios.Comprobar(ganadorDuelo == "Monstruos" && turnosDuelo == 1, "Un dragón más rápido gana en un solo turno");
    }
}
