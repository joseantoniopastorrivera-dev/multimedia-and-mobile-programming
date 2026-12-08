// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 3. Observer con IObservable<T> e IObserver<T>.
// Enunciado: la vida del jugador cambia y varios sistemas tienen que enterarse (la barra de vida,
// el sonido y el registro de logros) sin que el jugador los conozca.
//  - Vida implementa IObservable<int>: Subscribe() devuelve un IDisposable para darse de baja;
//  - cada sistema implementa IObserver<int> con OnNext (nuevo valor), OnError y OnCompleted;
//  - al morir, Vida llama a OnCompleted y ya no avisa más.
// El ejercicio 5 de 04 hace lo mismo con event; aquí se usan las interfaces estándar de .NET,
// que son la base de bibliotecas como Rx (Reactive Extensions) y UniRx en Unity.

class Ejercicio3
{
    public const string Titulo = "Observer con IObservable<T> e IObserver<T>";

    class Vida : IObservable<int>
    {
        readonly List<IObserver<int>> observadores = new();
        public int Actual { get; private set; }
        public bool Muerto => Actual == 0;

        public Vida(int inicial) => Actual = inicial;

        public IDisposable Subscribe(IObserver<int> observador)
        {
            observadores.Add(observador);
            observador.OnNext(Actual);      // El recién llegado recibe el valor actual
            return new Baja(() => observadores.Remove(observador));
        }

        public void Danar(int cantidad)
        {
            if (Muerto)
            {
                return;
            }
            Actual = Math.Max(0, Actual - cantidad);
            // Copia con ToList(): un observador podría darse de baja mientras avisamos
            foreach (var o in observadores.ToList())
            {
                o.OnNext(Actual);
            }
            if (Muerto)
            {
                foreach (var o in observadores.ToList())
                {
                    o.OnCompleted();
                }
                observadores.Clear();
            }
        }

        // Objeto que devuelve Subscribe: al hacer Dispose ejecuta la acción de baja una sola vez
        sealed class Baja : IDisposable
        {
            Action? accion;
            public Baja(Action accion) => this.accion = accion;
            public void Dispose()
            {
                accion?.Invoke();
                accion = null;
            }
        }
    }

    // Un observador que guarda en una lista todo lo que recibe
    class Registro : IObserver<int>
    {
        public string Nombre { get; }
        public List<string> Mensajes { get; } = new();
        public Registro(string nombre) => Nombre = nombre;

        public void OnNext(int valor) => Mensajes.Add($"vida {valor}");
        public void OnError(Exception error) => Mensajes.Add($"error {error.Message}");
        public void OnCompleted() => Mensajes.Add("fin");
    }

    public static void Ejecutar()
    {
        var vida = new Vida(10);
        var barra = new Registro("Barra");
        var sonido = new Registro("Sonido");

        vida.Subscribe(barra);
        IDisposable bajaSonido = vida.Subscribe(sonido);

        vida.Danar(3);
        bajaSonido.Dispose();           // El sonido se apaga: deja de recibir avisos
        bajaSonido.Dispose();           // Darse de baja dos veces no debe fallar
        vida.Danar(4);

        var logros = new Registro("Logros");
        // using con bloque: Dispose (la baja) se llama solo al salir de las llaves
        using (vida.Subscribe(logros))
        {
            vida.Danar(5);
            vida.Danar(1);              // Ya está muerto: no cambia nada ni avisa
        }

        foreach (var r in new[] { barra, sonido, logros })
        {
            Console.WriteLine($"  {r.Nombre,-7}: {string.Join(", ", r.Mensajes)}");
        }

        MenuEjercicios.Comprobar(string.Join(",", barra.Mensajes) == "vida 10,vida 7,vida 3,vida 0,fin", "La barra recibe todos los cambios y el fin");
        MenuEjercicios.Comprobar(string.Join(",", sonido.Mensajes) == "vida 10,vida 7", "El sonido deja de recibir avisos tras darse de baja");
        MenuEjercicios.Comprobar(logros.Mensajes[0] == "vida 3", "Un observador nuevo recibe el valor actual al suscribirse");
        MenuEjercicios.Comprobar(logros.Mensajes[^1] == "fin" && logros.Mensajes.Count == 3, "Tras la muerte no llegan más avisos");
        MenuEjercicios.Comprobar(vida.Actual == 0, "La vida no baja de 0");
    }
}
