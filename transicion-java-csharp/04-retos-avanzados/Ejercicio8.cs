// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 8. Genéricos con restricciones.
// Enunciado:
//  - escribe Maximo<T>(elementos), que solo acepte tipos comparables (where T : IComparable<T>);
//  - crea una ColaPrioridad<T> que mantenga los elementos ordenados al insertarlos, con un indexador
//    this[int] y una propiedad Cantidad;
//  - escribe CrearVarios<T>(n), que cree n objetos nuevos de cualquier clase con constructor vacío
//    (where T : new());
//  - demuestra dos diferencias con Java: en C# T existe en ejecución (typeof(T)) y se puede usar
//    default(T) y List<int> sin envolver los int en Integer.

class Ejercicio8
{
    public const string Titulo = "Genéricos con restricciones: máximo, cola con prioridad y new()";

    // where limita qué tipos se aceptan: así el compilador sabe que existe CompareTo
    static T Maximo<T>(IEnumerable<T> elementos) where T : IComparable<T>
    {
        using IEnumerator<T> recorrido = elementos.GetEnumerator();
        if (!recorrido.MoveNext())
        {
            throw new InvalidOperationException("La colección está vacía");
        }
        T maximo = recorrido.Current;
        while (recorrido.MoveNext())
        {
            if (recorrido.Current.CompareTo(maximo) > 0)
            {
                maximo = recorrido.Current;
            }
        }
        return maximo;
    }

    class ColaPrioridad<T> where T : IComparable<T>
    {
        private readonly List<T> elementos = new();

        public int Cantidad => elementos.Count;

        // Indexador: permite escribir cola[0] como si fuera un array
        public T this[int indice] => elementos[indice];

        // Inserta en su sitio para que la lista siempre esté ordenada de menor a mayor
        public void Meter(T elemento)
        {
            int i = 0;
            while (i < elementos.Count && elementos[i].CompareTo(elemento) <= 0)
            {
                i++;
            }
            elementos.Insert(i, elemento);
        }

        // Saca el menor, que siempre está en la posición 0
        public T Sacar()
        {
            if (elementos.Count == 0)
            {
                throw new InvalidOperationException("La cola está vacía");
            }
            T primero = elementos[0];
            elementos.RemoveAt(0);
            return primero;
        }
    }

    // Una tarea con prioridad: implementa IComparable para poder entrar en la cola
    class Tarea : IComparable<Tarea>
    {
        public string Nombre { get; set; } = "";
        public int Prioridad { get; set; }

        public int CompareTo(Tarea? otra) => otra == null ? 1 : Prioridad.CompareTo(otra.Prioridad);
    }

    // new() exige un constructor sin parámetros: por eso se puede hacer new T()
    static List<T> CrearVarios<T>(int cantidad) where T : new()
    {
        var lista = new List<T>();
        for (int i = 0; i < cantidad; i++)
        {
            lista.Add(new T());
        }
        return lista;
    }

    // default(T) es 0 para números, false para bool y null para clases
    static T? PrimeroODefecto<T>(List<T> lista) => lista.Count > 0 ? lista[0] : default;

    public static void Ejecutar()
    {
        MenuEjercicios.Comprobar(Maximo(new[] { 3, 9, 2 }) == 9, "Maximo con enteros");
        MenuEjercicios.Comprobar(Maximo(new List<string> { "pera", "uva", "manzana" }) == "uva", "Maximo con cadenas (orden alfabético)");

        var cola = new ColaPrioridad<Tarea>();
        cola.Meter(new Tarea { Nombre = "Compilar", Prioridad = 2 });
        cola.Meter(new Tarea { Nombre = "Arreglar bug", Prioridad = 1 });
        cola.Meter(new Tarea { Nombre = "Documentar", Prioridad = 3 });
        cola.Meter(new Tarea { Nombre = "Probar", Prioridad = 2 });
        Console.WriteLine("Orden de la cola: " + string.Join(", ", Enumerable.Range(0, cola.Cantidad).Select(i => cola[i].Nombre)));
        MenuEjercicios.Comprobar(cola[0].Nombre == "Arreglar bug" && cola[2].Nombre == "Probar", "La cola ordena por prioridad y respeta el orden de llegada en los empates");
        MenuEjercicios.Comprobar(cola.Sacar().Nombre == "Arreglar bug" && cola.Cantidad == 3, "Sacar devuelve la tarea más urgente");

        List<Tarea> nuevas = CrearVarios<Tarea>(3);
        MenuEjercicios.Comprobar(nuevas.Count == 3 && nuevas[0] != nuevas[1], "CrearVarios hace new T() de objetos distintos");

        MenuEjercicios.Comprobar(typeof(List<int>) != typeof(List<string>), "En C# List<int> y List<string> son tipos distintos en ejecución (en Java se borran)");
        MenuEjercicios.Comprobar(PrimeroODefecto(new List<int>()) == 0 && PrimeroODefecto(new List<string>()) == null, "default(T) vale 0 para int y null para string");

        // Esta línea no compila: object no implementa IComparable<object>
        // Maximo(new object[] { 1, "a" });
    }
}
