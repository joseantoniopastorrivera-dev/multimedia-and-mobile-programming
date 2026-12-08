// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 5. Lista de reproducción con LinkedList<T>.
// Enunciado: la música de un juego se gestiona con una lista doblemente enlazada de pistas:
//  - Siguiente() y Anterior() se mueven por los nodos; al llegar a un extremo vuelven al otro (bucle);
//  - InsertarDespues() mete una pista justo después de la que suena, sin recorrer la lista;
//  - Quitar() elimina la pista actual y pasa a la siguiente.
// En una LinkedList<T> cada elemento vive en un LinkedListNode<T> que conoce a su anterior (Previous)
// y a su siguiente (Next). Insertar o borrar junto a un nodo que ya tenemos cuesta O(1),
// mientras que en una List<T> hay que desplazar todos los elementos de detrás.

class Ejercicio5
{
    public const string Titulo = "LinkedList<T>: lista de reproducción circular";

    class ListaReproduccion
    {
        readonly LinkedList<string> pistas;
        LinkedListNode<string>? actual;

        public ListaReproduccion(IEnumerable<string> canciones)
        {
            pistas = new LinkedList<string>(canciones);
            actual = pistas.First;     // null si la lista está vacía
        }

        public string? Actual => actual?.Value;

        public string? Siguiente()
        {
            // ?. corta si actual es null; ?? elige First cuando no hay Next (estamos en el último)
            actual = actual?.Next ?? pistas.First;
            return Actual;
        }

        public string? Anterior()
        {
            actual = actual?.Previous ?? pistas.Last;
            return Actual;
        }

        public void InsertarDespues(string pista)
        {
            if (actual == null)
            {
                actual = pistas.AddFirst(pista);
                return;
            }
            pistas.AddAfter(actual, pista);
        }

        public void Quitar()
        {
            if (actual == null)
            {
                return;
            }
            // Guardamos el siguiente antes de borrar: después el nodo ya no está en la lista
            LinkedListNode<string>? siguiente = actual.Next ?? pistas.First;
            pistas.Remove(actual);
            actual = pistas.Count == 0 ? null : siguiente;
        }

        public override string ToString() => string.Join(" > ", pistas);
    }

    public static void Ejecutar()
    {
        var lista = new ListaReproduccion(new[] { "Menú", "Bosque", "Cueva", "Jefe" });
        Console.WriteLine($"Lista: {lista}");

        MenuEjercicios.Comprobar(lista.Actual == "Menú", "Empieza por la primera pista");
        lista.Siguiente();
        lista.Siguiente();
        MenuEjercicios.Comprobar(lista.Actual == "Cueva", "Dos veces Siguiente llega a «Cueva»");

        lista.Siguiente();
        MenuEjercicios.Comprobar(lista.Siguiente() == "Menú", "Después de la última vuelve a la primera");
        MenuEjercicios.Comprobar(lista.Anterior() == "Jefe", "Anterior desde la primera va a la última");

        lista.Anterior();                       // Cueva
        lista.InsertarDespues("Tienda");
        Console.WriteLine($"Con «Tienda»: {lista}");
        MenuEjercicios.Comprobar(lista.ToString() == "Menú > Bosque > Cueva > Tienda > Jefe", "«Tienda» queda justo después de «Cueva»");

        lista.Siguiente();                      // Tienda
        lista.Quitar();
        MenuEjercicios.Comprobar(lista.Actual == "Jefe" && !lista.ToString().Contains("Tienda"), "Quitar borra la pista y pasa a la siguiente");

        lista.Quitar();                         // Quita «Jefe», la última: vuelve a la primera
        MenuEjercicios.Comprobar(lista.Actual == "Menú", "Quitar la última pasa a la primera");

        var vacia = new ListaReproduccion(Array.Empty<string>());
        MenuEjercicios.Comprobar(vacia.Siguiente() == null && vacia.Anterior() == null, "Con la lista vacía no falla y devuelve null");
        vacia.InsertarDespues("Créditos");
        MenuEjercicios.Comprobar(vacia.Actual == "Créditos", "Insertar en una lista vacía la convierte en la pista actual");
    }
}
