// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 7. Búfer circular genérico propio.
// Enunciado: para "rebobinar el tiempo" un juego guarda las últimas N posiciones del jugador.
// Crea una clase genérica BuferCircular<T> con capacidad fija que:
//  - Agregar(x): guarda x; si está lleno, sobrescribe el elemento más antiguo;
//  - Count, Capacidad y el indexador this[i] (0 = el más antiguo que queda);
//  - QuitarUltimo(): saca el más reciente (para rebobinar paso a paso);
//  - implementa IEnumerable<T> para poder usar foreach y LINQ, del más antiguo al más reciente.
// Por dentro es un array y dos números (inicio y cantidad): nunca se mueve ningún elemento,
// solo avanzan los índices con el operador módulo %.

using System.Collections;

class Ejercicio7
{
    public const string Titulo = "Búfer circular genérico para rebobinar posiciones";

    class BuferCircular<T> : IEnumerable<T>
    {
        readonly T[] datos;
        int inicio;     // Índice del elemento más antiguo
        public int Count { get; private set; }
        public int Capacidad => datos.Length;

        public BuferCircular(int capacidad)
        {
            if (capacidad <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidad), "La capacidad debe ser mayor que 0");
            }
            datos = new T[capacidad];
        }

        public void Agregar(T elemento)
        {
            // La posición libre está Count casillas después del inicio, dando la vuelta con %
            datos[(inicio + Count) % Capacidad] = elemento;
            if (Count < Capacidad)
            {
                Count++;
            }
            else
            {
                inicio = (inicio + 1) % Capacidad;  // Lleno: el más antiguo se acaba de sobrescribir
            }
        }

        public T QuitarUltimo()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("El búfer está vacío");
            }
            Count--;
            int indice = (inicio + Count) % Capacidad;
            T elemento = datos[indice];
            datos[indice] = default!;   // Soltamos la referencia para que el recolector de basura pueda liberarla
            return elemento;
        }

        // Indexador: permite escribir bufer[0] como si fuera un array
        public T this[int i]
        {
            get
            {
                if (i < 0 || i >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(i));
                }
                return datos[(inicio + i) % Capacidad];
            }
        }

        // yield return construye el enumerador por nosotros
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
            {
                yield return this[i];
            }
        }

        // IEnumerable<T> hereda de la interfaz antigua IEnumerable, que no es genérica: la implementamos
        // de forma explícita y delegamos en la genérica
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public static void Ejecutar()
    {
        var posiciones = new BuferCircular<(int X, int Y)>(4);
        for (int paso = 1; paso <= 6; paso++)
        {
            posiciones.Agregar((paso, paso * 2));
        }
        Console.WriteLine("Últimas posiciones: " + string.Join(" ", posiciones));

        MenuEjercicios.Comprobar(posiciones.Count == 4, "Con capacidad 4 solo quedan 4 posiciones");
        MenuEjercicios.Comprobar(posiciones[0] == (3, 6) && posiciones[3] == (6, 12), "Se han perdido las dos más antiguas");
        MenuEjercicios.Comprobar(posiciones.Select(p => p.X).SequenceEqual(new[] { 3, 4, 5, 6 }), "foreach y LINQ las recorren de la más antigua a la más reciente");

        var rebobinado = new List<(int, int)>();
        while (posiciones.Count > 0)
        {
            rebobinado.Add(posiciones.QuitarUltimo());
        }
        MenuEjercicios.Comprobar(rebobinado[0] == (6, 12) && rebobinado[^1] == (3, 6), "Rebobinar devuelve las posiciones de la más reciente a la más antigua");

        posiciones.Agregar((9, 9));
        MenuEjercicios.Comprobar(posiciones.Count == 1 && posiciones[0] == (9, 9), "Tras vaciarlo se puede volver a usar");

        bool lanzo = false;
        try
        {
            _ = new BuferCircular<string>(1).QuitarUltimo();
        }
        catch (InvalidOperationException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Quitar de un búfer vacío lanza InvalidOperationException");

        var nombres = new BuferCircular<string>(2);
        nombres.Agregar("a");
        nombres.Agregar("b");
        nombres.Agregar("c");
        MenuEjercicios.Comprobar(string.Concat(nombres) == "bc", "También funciona con string (es genérico)");
    }
}
