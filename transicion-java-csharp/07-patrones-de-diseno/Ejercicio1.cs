// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 1. Singleton con Lazy<T>: el GameManager.
// Enunciado: un juego necesita un único GameManager que guarde la puntuación y el nivel actual.
//  - Solo puede existir una instancia: el constructor es privado;
//  - se obtiene con la propiedad estática Instancia, que la crea la primera vez que se pide (perezosa);
//  - Lazy<T> garantiza que, aunque varios hilos la pidan a la vez, el constructor se ejecute una sola vez;
//  - cuenta cuántas veces se ha ejecutado el constructor para demostrarlo.
// En Unity el GameManager suele ser un MonoBehaviour con un campo static Instance y DontDestroyOnLoad.
// Aviso: abusar de los singletons crea dependencias ocultas. Úsalos para servicios realmente únicos.

class Ejercicio1
{
    public const string Titulo = "Singleton con Lazy<T>: el GameManager";

    // sealed: nadie puede heredar de él y crear una segunda instancia desde una subclase
    sealed class GameManager
    {
        // Lazy<T> recibe la función que crea el objeto, pero no la llama hasta que se pide Value
        static readonly Lazy<GameManager> instancia = new(() => new GameManager());

        public static GameManager Instancia => instancia.Value;
        public static bool Creado => instancia.IsValueCreated;

        // Interlocked.Increment suma 1 de forma segura aunque varios hilos lo hagan a la vez
        static int constructores;
        public static int VecesConstruido => constructores;

        public int Puntos { get; private set; }
        public int Nivel { get; private set; } = 1;

        private GameManager()
        {
            Interlocked.Increment(ref constructores);
        }

        public void SumarPuntos(int puntos) => Puntos += puntos;
        public void SubirNivel() => Nivel++;
    }

    public static void Ejecutar()
    {
        MenuEjercicios.Comprobar(!GameManager.Creado, "Al empezar, el GameManager todavía no existe (es perezoso)");

        GameManager.Instancia.SumarPuntos(100);
        GameManager.Instancia.SubirNivel();
        var a = GameManager.Instancia;
        var b = GameManager.Instancia;

        Console.WriteLine($"Puntos: {a.Puntos}, nivel: {a.Nivel}");
        MenuEjercicios.Comprobar(GameManager.Creado, "Después de usarlo, ya existe");
        // ReferenceEquals compara si son el mismo objeto en memoria, no si se parecen
        MenuEjercicios.Comprobar(ReferenceEquals(a, b), "Las dos referencias apuntan al mismo objeto");
        MenuEjercicios.Comprobar(b.Puntos == 100 && b.Nivel == 2, "Los cambios hechos desde una referencia se ven en la otra");

        // 50 tareas piden la instancia a la vez en varios hilos
        var tareas = Enumerable.Range(0, 50).Select(_ => Task.Run(() => GameManager.Instancia)).ToArray();
        Task.WaitAll(tareas);
        MenuEjercicios.Comprobar(tareas.All(t => ReferenceEquals(t.Result, a)), "Desde 50 tareas en paralelo se obtiene siempre la misma instancia");
        MenuEjercicios.Comprobar(GameManager.VecesConstruido == 1, "El constructor se ha ejecutado una sola vez");
    }
}
