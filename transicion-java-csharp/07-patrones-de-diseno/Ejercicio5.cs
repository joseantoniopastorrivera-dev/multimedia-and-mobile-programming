// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 5. Strategy: comportamientos de enemigo intercambiables.
// Enunciado: un enemigo decide cada turno hacia dónde moverse en una recta (posiciones enteras).
// Su forma de decidir es una estrategia, IEstrategia, que se puede cambiar en plena partida:
//  - Perseguir: da un paso hacia el jugador;
//  - Huir: da un paso alejándose, sin salir de los límites del mapa [0, 20];
//  - Patrullar: va y viene entre dos puntos, sin hacer caso al jugador.
// El enemigo pasa a Huir cuando su vida baja de 30 %. En lugar de un switch gigante dentro de
// Enemigo, cada comportamiento vive en su propia clase: añadir uno nuevo no obliga a tocar las demás.

class Ejercicio5
{
    public const string Titulo = "Strategy: comportamientos de enemigo intercambiables";

    interface IEstrategia
    {
        int SiguientePosicion(int enemigo, int jugador);
    }

    class Perseguir : IEstrategia
    {
        // Math.Sign devuelve -1, 0 o 1: la dirección hacia el jugador
        public int SiguientePosicion(int enemigo, int jugador) => enemigo + Math.Sign(jugador - enemigo);
    }

    class Huir : IEstrategia
    {
        public int SiguientePosicion(int enemigo, int jugador)
        {
            int direccion = enemigo >= jugador ? 1 : -1;
            return Math.Clamp(enemigo + direccion, 0, 20);
        }
    }

    class Patrullar : IEstrategia
    {
        readonly int desde, hasta;
        int sentido = 1;

        public Patrullar(int desde, int hasta)
        {
            this.desde = desde;
            this.hasta = hasta;
        }

        public int SiguientePosicion(int enemigo, int jugador)
        {
            // Al llegar a un extremo se da la vuelta
            if (enemigo >= hasta)
            {
                sentido = -1;
            }
            else if (enemigo <= desde)
            {
                sentido = 1;
            }
            return enemigo + sentido;
        }
    }

    class Enemigo
    {
        public int Posicion { get; private set; }
        public int Vida { get; private set; } = 100;
        public IEstrategia Estrategia { get; set; }

        public Enemigo(int posicion, IEstrategia estrategia)
        {
            Posicion = posicion;
            Estrategia = estrategia;
        }

        public void Recibir(int dano)
        {
            Vida -= dano;
            if (Vida < 30 && Estrategia is not Huir)
            {
                Estrategia = new Huir();    // Cambio de comportamiento en tiempo de ejecución
            }
        }

        public void Turno(int jugador) => Posicion = Estrategia.SiguientePosicion(Posicion, jugador);
    }

    public static void Ejecutar()
    {
        var guardia = new Enemigo(5, new Patrullar(3, 6));
        var recorrido = new List<int>();
        for (int i = 0; i < 8; i++)
        {
            guardia.Turno(jugador: 15);     // Argumento con nombre: deja claro qué es el 15
            recorrido.Add(guardia.Posicion);
        }
        Console.WriteLine($"Patrulla: {string.Join(" ", recorrido)}");
        MenuEjercicios.Comprobar(recorrido.SequenceEqual(new[] { 6, 5, 4, 3, 4, 5, 6, 5 }), "La patrulla va y viene entre 3 y 6");

        guardia.Estrategia = new Perseguir();
        for (int i = 0; i < 5; i++)
        {
            guardia.Turno(jugador: 8);
        }
        MenuEjercicios.Comprobar(guardia.Posicion == 8, "Persiguiendo, llega al jugador y se queda con él");

        guardia.Recibir(50);
        MenuEjercicios.Comprobar(guardia.Estrategia is Perseguir, "Con 50 de vida sigue persiguiendo");
        guardia.Recibir(25);
        MenuEjercicios.Comprobar(guardia.Estrategia is Huir, "Por debajo del 30 % cambia solo a Huir");

        for (int i = 0; i < 20; i++)
        {
            guardia.Turno(jugador: 7);
        }
        Console.WriteLine($"Huyendo del jugador en 7, el guardia acaba en {guardia.Posicion}");
        MenuEjercicios.Comprobar(guardia.Posicion == 20, "Huyendo se aleja hasta el borde del mapa y no lo atraviesa");
    }
}
