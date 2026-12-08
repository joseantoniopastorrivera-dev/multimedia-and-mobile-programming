// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 2. Object pool: reciclar balas en lugar de crearlas.
// Enunciado: una nave dispara muchas balas por segundo. Crear y destruir objetos sin parar provoca
// pausas del recolector de basura (en Unity, además, Instantiate y Destroy son lentos).
// Crea un Pool<T> genérico que:
//  - Pedir(): devuelve un objeto libre o crea uno nuevo si no queda ninguno;
//  - Devolver(obj): lo guarda para reutilizarlo y lo "resetea" con una acción que recibe el pool;
//  - lleve la cuenta de los objetos creados y de los que están libres;
//  - no permita devolver dos veces el mismo objeto.
// Simula 100 fotogramas disparando y comprueba que se crean muy pocas balas.
// Unity trae su propio ObjectPool<T> en UnityEngine.Pool, con la misma idea.

class Ejercicio2
{
    public const string Titulo = "Object pool: reciclar balas";

    class Bala
    {
        public float X { get; set; }
        public bool Activa { get; set; }
    }

    // where T : class -> solo tipos referencia, para poder comprobar duplicados por referencia
    class Pool<T> where T : class
    {
        readonly Stack<T> libres = new();
        // ReferenceEqualityComparer compara por referencia aunque T sobrescriba Equals
        readonly HashSet<T> enPool = new(ReferenceEqualityComparer.Instance);
        readonly Func<T> crear;
        readonly Action<T> resetear;

        public int Creados { get; private set; }
        public int Libres => libres.Count;

        public Pool(Func<T> crear, Action<T> resetear)
        {
            this.crear = crear;
            this.resetear = resetear;
        }

        public T Pedir()
        {
            if (libres.TryPop(out T? obj))
            {
                enPool.Remove(obj);
                return obj;
            }
            Creados++;
            return crear();
        }

        public void Devolver(T obj)
        {
            // HashSet.Add devuelve false si ya estaba: un objeto devuelto dos veces se entregaría a dos usuarios
            if (!enPool.Add(obj))
            {
                throw new InvalidOperationException("Ese objeto ya está en el pool");
            }
            resetear(obj);
            libres.Push(obj);
        }
    }

    public static void Ejecutar()
    {
        var pool = new Pool<Bala>(() => new Bala(), b => { b.X = 0; b.Activa = false; });
        var enVuelo = new List<Bala>();
        int disparos = 0;

        for (int frame = 0; frame < 100; frame++)
        {
            // Cada 5 fotogramas se dispara una bala
            if (frame % 5 == 0)
            {
                Bala bala = pool.Pedir();
                bala.Activa = true;
                enVuelo.Add(bala);
                disparos++;
            }

            // Las balas avanzan 2 unidades por fotograma y desaparecen al pasar de 30
            foreach (Bala bala in enVuelo)
            {
                bala.X += 2;
            }
            // ToList() hace una copia: no se puede modificar una lista mientras se recorre con foreach
            foreach (Bala bala in enVuelo.Where(b => b.X > 30).ToList())
            {
                enVuelo.Remove(bala);
                pool.Devolver(bala);
            }
        }

        Console.WriteLine($"Disparos: {disparos}, balas creadas: {pool.Creados}, en vuelo: {enVuelo.Count}, libres: {pool.Libres}");
        MenuEjercicios.Comprobar(disparos == 20, "Se han disparado 20 balas");
        // Una bala vive 16 fotogramas (32 > 30) y se dispara cada 5: como mucho hay 4 a la vez
        MenuEjercicios.Comprobar(pool.Creados == 4, "Solo se han creado 4 balas: el resto se han reciclado");
        MenuEjercicios.Comprobar(pool.Creados == enVuelo.Count + pool.Libres, "Todas las balas creadas están en vuelo o libres");

        Bala reciclada = pool.Pedir();
        MenuEjercicios.Comprobar(reciclada.X == 0 && !reciclada.Activa, "Una bala reciclada llega reseteada");

        pool.Devolver(reciclada);
        bool lanzo = false;
        try
        {
            pool.Devolver(reciclada);
        }
        catch (InvalidOperationException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Devolver dos veces la misma bala lanza una excepción");
    }
}
