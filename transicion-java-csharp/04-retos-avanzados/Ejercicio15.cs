// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 15. Sistema de componentes al estilo de Unity.
// Enunciado: imita en consola cómo organiza Unity un juego:
//  - una clase abstracta Componente con Start() opcional (virtual) y Update(dt) obligatorio (abstract);
//  - un ObjetoJuego con nombre, posición y una lista de componentes, con los métodos genéricos
//    AgregarComponente<T>() y ObtenerComponente<T>(), como AddComponent y GetComponent;
//  - los componentes Movimiento (avanza en X según la velocidad y el tiempo), Gravedad (cae hasta el
//    suelo, y = 0) y Vida (con un evento Muerto);
//  - una escena que actualiza todos los objetos fotograma a fotograma y quita los que mueren.
// Es composición en lugar de herencia: el comportamiento se arma juntando piezas.

class Ejercicio15
{
    public const string Titulo = "Componentes al estilo Unity: AddComponent, GetComponent y Update";

    abstract class Componente
    {
        // null! le dice al compilador "confía, se asigna justo después de crearlo"
        public ObjetoJuego Objeto { get; set; } = null!;

        public virtual void Start() { }                 // Opcional: se puede sobrescribir o no
        public abstract void Update(float deltaTime);   // Obligatorio en cada componente
    }

    class ObjetoJuego
    {
        private readonly List<Componente> componentes = new();

        public string Nombre { get; }
        public (float X, float Y) Posicion { get; set; }

        public ObjetoJuego(string nombre, float x, float y)
        {
            Nombre = nombre;
            Posicion = (x, y);
        }

        // where T : Componente, new(): T es un componente y se puede crear con new T()
        public T AgregarComponente<T>() where T : Componente, new()
        {
            var componente = new T { Objeto = this };
            componentes.Add(componente);
            componente.Start();
            return componente;
        }

        // OfType<T> filtra por tipo; FirstOrDefault devuelve null si no hay ninguno
        public T? ObtenerComponente<T>() where T : Componente => componentes.OfType<T>().FirstOrDefault();

        public void Update(float deltaTime)
        {
            foreach (Componente c in componentes)
            {
                c.Update(deltaTime);
            }
        }
    }

    class Movimiento : Componente
    {
        public float VelocidadX { get; set; } = 2f;    // unidades por segundo

        public override void Update(float deltaTime)
        {
            // Multiplicar por deltaTime hace que la velocidad no dependa de los fotogramas por segundo
            Objeto.Posicion = (Objeto.Posicion.X + VelocidadX * deltaTime, Objeto.Posicion.Y);
        }
    }

    class Gravedad : Componente
    {
        private float velocidadY;
        public float Fuerza { get; set; } = 9.8f;

        public override void Update(float deltaTime)
        {
            velocidadY -= Fuerza * deltaTime;
            float y = Objeto.Posicion.Y + velocidadY * deltaTime;
            if (y <= 0)
            {
                y = 0;              // Toca el suelo
                velocidadY = 0;
            }
            Objeto.Posicion = (Objeto.Posicion.X, y);
        }
    }

    class Vida : Componente
    {
        public int Puntos { get; private set; }
        public event Action<ObjetoJuego>? Muerto;

        public override void Start() => Puntos = 100;   // Se inicializa al añadirse, como en Unity

        public void RecibirDanio(int danio)
        {
            if (Puntos <= 0)
            {
                return;
            }
            Puntos = Math.Max(0, Puntos - danio);
            if (Puntos == 0)
            {
                Muerto?.Invoke(Objeto);
            }
        }

        public override void Update(float deltaTime) { }
    }

    public static void Ejecutar()
    {
        var escena = new List<ObjetoJuego>();

        var jugador = new ObjetoJuego("Jugador", 0, 5);
        jugador.AgregarComponente<Movimiento>();
        jugador.AgregarComponente<Gravedad>();
        escena.Add(jugador);

        var enemigo = new ObjetoJuego("Enemigo", 10, 0);
        Vida vidaEnemigo = enemigo.AgregarComponente<Vida>();
        // Al morir, el objeto se apunta para quitarlo (no se puede quitar de la lista mientras se recorre)
        var aDestruir = new List<ObjetoJuego>();
        vidaEnemigo.Muerto += objeto => aDestruir.Add(objeto);
        escena.Add(enemigo);

        // Bucle de juego: 20 fotogramas de 0,1 segundos = 2 segundos
        const float deltaTime = 0.1f;
        for (int fotograma = 1; fotograma <= 20; fotograma++)
        {
            foreach (ObjetoJuego objeto in escena)
            {
                objeto.Update(deltaTime);
            }
            if (fotograma % 5 == 0)
            {
                vidaEnemigo.RecibirDanio(30);
            }
            escena.RemoveAll(aDestruir.Contains);
            aDestruir.Clear();
        }
        Console.WriteLine($"Jugador en ({jugador.Posicion.X:F2}, {jugador.Posicion.Y:F2}); objetos en escena: {escena.Count}");

        MenuEjercicios.Comprobar(MathF.Abs(jugador.Posicion.X - 4f) < 1e-3f, "Con velocidad 2 durante 2 segundos avanza 4 unidades");
        MenuEjercicios.Comprobar(jugador.Posicion.Y == 0, "La gravedad lo deja en el suelo y no lo atraviesa");
        MenuEjercicios.Comprobar(vidaEnemigo.Puntos == 0 && !escena.Contains(enemigo), "El enemigo muere tras 4 golpes de 30 y el evento lo saca de la escena");
        MenuEjercicios.Comprobar(jugador.ObtenerComponente<Vida>() == null, "ObtenerComponente devuelve null si el objeto no tiene ese componente");
        MenuEjercicios.Comprobar(jugador.ObtenerComponente<Movimiento>()?.VelocidadX == 2f, "ObtenerComponente devuelve el componente con su tipo concreto, sin cast");
    }
}
