// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 4. Command: controles reasignables, deshacer y repetición.
// Enunciado: cada acción del jugador es un objeto que implementa IComando con Ejecutar() y Deshacer().
//  - Un mapa tecla -> comando permite cambiar los controles sin tocar el código del jugador;
//  - el historial de comandos permite deshacer (como en un juego de puzles por turnos);
//  - guardando los comandos se puede repetir la partida (replay) sobre otro personaje nuevo.
// La clave del patrón: quien pulsa la tecla no sabe qué hace el comando; solo llama a Ejecutar().
// Así el mismo comando sirve para el teclado, el mando, la IA o una repetición grabada.

class Ejercicio4
{
    public const string Titulo = "Command: controles, deshacer y repetición";

    class Personaje
    {
        public int X { get; set; }
        public int Y { get; set; }
        public override string ToString() => $"({X}, {Y})";
    }

    interface IComando
    {
        void Ejecutar(Personaje p);
        void Deshacer(Personaje p);
    }

    // Un record es una forma corta de escribir una clase inmutable con constructor
    record Mover(int Dx, int Dy) : IComando
    {
        public void Ejecutar(Personaje p) { p.X += Dx; p.Y += Dy; }
        public void Deshacer(Personaje p) { p.X -= Dx; p.Y -= Dy; }
    }

    // Este comando guarda estado que cambia, así que no es un record sino una clase.
    // (int x, int y) tras el nombre es un constructor primario (C# 12): los parámetros se ven en toda la clase
    class Teletransportar(int x, int y) : IComando
    {
        // Para deshacer un teletransporte hay que recordar de dónde se venía. Como el mismo comando
        // se puede ejecutar varias veces, guardamos una pila de posiciones anteriores
        readonly Stack<(int, int)> anteriores = new();

        public void Ejecutar(Personaje p)
        {
            anteriores.Push((p.X, p.Y));
            (p.X, p.Y) = (x, y);
        }

        public void Deshacer(Personaje p) => (p.X, p.Y) = anteriores.Pop();
    }

    class Controlador
    {
        readonly Dictionary<char, IComando> teclas = new();
        readonly Stack<IComando> historial = new();
        public List<IComando> Grabacion { get; } = new();

        public void Asignar(char tecla, IComando comando) => teclas[tecla] = comando;

        public void Pulsar(char tecla, Personaje p)
        {
            if (!teclas.TryGetValue(tecla, out IComando? comando))
            {
                return;     // Tecla sin asignar: no hace nada
            }
            comando.Ejecutar(p);
            historial.Push(comando);
            Grabacion.Add(comando);
        }

        public void Deshacer(Personaje p)
        {
            if (historial.TryPop(out IComando? comando))
            {
                comando.Deshacer(p);
                Grabacion.RemoveAt(Grabacion.Count - 1);
            }
        }
    }

    public static void Ejecutar()
    {
        var jugador = new Personaje();
        var control = new Controlador();
        control.Asignar('w', new Mover(0, 1));
        control.Asignar('d', new Mover(1, 0));
        control.Asignar('t', new Teletransportar(10, 10));

        foreach (char tecla in "wwdxd")     // La x no está asignada
        {
            control.Pulsar(tecla, jugador);
        }
        Console.WriteLine($"Tras «wwdxd»: {jugador}");
        MenuEjercicios.Comprobar(jugador.X == 2 && jugador.Y == 2, "Dos arriba y dos a la derecha: (2, 2); la x se ignora");

        control.Pulsar('t', jugador);
        control.Pulsar('w', jugador);
        MenuEjercicios.Comprobar(jugador.X == 10 && jugador.Y == 11, "Teletransporte a (10, 10) y un paso arriba");

        control.Deshacer(jugador);
        control.Deshacer(jugador);
        MenuEjercicios.Comprobar(jugador.X == 2 && jugador.Y == 2, "Deshacer dos veces vuelve a (2, 2), de antes del teletransporte");

        // Reasignar controles: ahora la w mueve hacia abajo (controles invertidos)
        control.Asignar('w', new Mover(0, -1));
        control.Pulsar('w', jugador);
        MenuEjercicios.Comprobar(jugador.Y == 1, "Con los controles reasignados, la w baja");

        // Repetición: los mismos comandos sobre un personaje nuevo dan la misma posición final
        var fantasma = new Personaje();
        foreach (IComando comando in control.Grabacion)
        {
            comando.Ejecutar(fantasma);
        }
        Console.WriteLine($"Jugador {jugador}, repetición {fantasma}, {control.Grabacion.Count} comandos grabados");
        MenuEjercicios.Comprobar(fantasma.X == jugador.X && fantasma.Y == jugador.Y, "La repetición acaba en la misma posición que el jugador");
    }
}
