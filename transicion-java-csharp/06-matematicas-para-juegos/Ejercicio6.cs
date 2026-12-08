// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 6. Azar controlado: semillas, barajar y botín ponderado.
// Enunciado: el azar de un juego tiene que poder repetirse (para depurar o para partidas compartidas):
//  - new Random(semilla) da siempre la misma secuencia con la misma semilla;
//  - Barajar(lista, random): algoritmo de Fisher-Yates, que deja todas las ordenaciones igual de probables;
//  - TablaBotin: cada objeto tiene un peso; la probabilidad de que salga es su peso entre la suma de pesos;
//  - tira el botín 100 000 veces y comprueba que las frecuencias se parecen a las probabilidades.
// Con new Random() sin semilla cada ejecución es distinta: bien para jugar, mal para probar.
// Random.Shared existe desde .NET 6 para no crear objetos Random sin parar, pero no admite semilla.

class Ejercicio6
{
    public const string Titulo = "Random con semilla, Fisher-Yates y botín ponderado";

    // T es genérico: sirve para barajar cartas, enemigos o niveles
    static void Barajar<T>(IList<T> lista, Random random)
    {
        // Recorremos de atrás hacia delante y cambiamos cada posición con otra al azar de las anteriores
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);     // Next(n) da un entero entre 0 y n - 1
            (lista[i], lista[j]) = (lista[j], lista[i]);    // Intercambio con tuplas, sin variable auxiliar
        }
    }

    class TablaBotin
    {
        readonly List<(string Objeto, int Peso)> entradas = new();
        int pesoTotal;

        public TablaBotin Agregar(string objeto, int peso)
        {
            entradas.Add((objeto, peso));
            pesoTotal += peso;
            return this;    // Devolver this permite encadenar llamadas: .Agregar(...).Agregar(...)
        }

        public double Probabilidad(string objeto) => (double)entradas.Single(e => e.Objeto == objeto).Peso / pesoTotal;

        public string Tirar(Random random)
        {
            // Un número entre 0 y pesoTotal - 1 cae dentro del tramo de uno de los objetos
            int tirada = random.Next(pesoTotal);
            foreach (var (objeto, peso) in entradas)
            {
                if (tirada < peso)
                {
                    return objeto;
                }
                tirada -= peso;
            }
            throw new InvalidOperationException("La tabla de botín está vacía");
        }
    }

    public static void Ejecutar()
    {
        var a = new Random(2026);
        var b = new Random(2026);
        int[] secuenciaA = Enumerable.Range(0, 10).Select(_ => a.Next(100)).ToArray();
        int[] secuenciaB = Enumerable.Range(0, 10).Select(_ => b.Next(100)).ToArray();
        Console.WriteLine($"Semilla 2026: {string.Join(" ", secuenciaA)}");
        MenuEjercicios.Comprobar(secuenciaA.SequenceEqual(secuenciaB), "Misma semilla, misma secuencia");

        var cartas = Enumerable.Range(1, 10).ToList();
        Barajar(cartas, new Random(7));
        Console.WriteLine($"Cartas barajadas: {string.Join(" ", cartas)}");
        MenuEjercicios.Comprobar(cartas.Order().SequenceEqual(Enumerable.Range(1, 10)), "Barajar no pierde ni repite cartas");
        MenuEjercicios.Comprobar(!cartas.SequenceEqual(Enumerable.Range(1, 10)), "Las cartas ya no están en orden");

        // Con 3 cartas hay 6 ordenaciones posibles: en 60 000 barajadas cada una debería salir unas 10 000 veces
        var random = new Random(99);
        var cuenta = new Dictionary<string, int>();
        for (int i = 0; i < 60_000; i++)
        {
            var mano = new List<char> { 'A', 'B', 'C' };
            Barajar(mano, random);
            string clave = new string(mano.ToArray());
            cuenta[clave] = cuenta.GetValueOrDefault(clave) + 1;
        }
        MenuEjercicios.Comprobar(cuenta.Count == 6 && cuenta.Values.All(n => n > 9_500 && n < 10_500), "Fisher-Yates reparte por igual las 6 ordenaciones de 3 cartas");

        var botin = new TablaBotin().Agregar("Moneda", 70).Agregar("Poción", 25).Agregar("Espada legendaria", 5);
        var tiradas = new Dictionary<string, int>();
        var dado = new Random(42);
        const int Total = 100_000;
        for (int i = 0; i < Total; i++)
        {
            string objeto = botin.Tirar(dado);
            tiradas[objeto] = tiradas.GetValueOrDefault(objeto) + 1;
        }
        foreach (var (objeto, veces) in tiradas.OrderByDescending(par => par.Value))
        {
            Console.WriteLine($"  {objeto,-18} {veces,6} veces ({100.0 * veces / Total:F1} %, esperado {100 * botin.Probabilidad(objeto):F0} %)");
        }
        bool parecidas = tiradas.All(par => Math.Abs((double)par.Value / Total - botin.Probabilidad(par.Key)) < 0.01);
        MenuEjercicios.Comprobar(parecidas, "Las frecuencias se alejan menos de un 1 % de las probabilidades");
    }
}
