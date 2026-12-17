// Ejercicio 44. Cola con dos pilas.
// Enunciado: implementa una cola (FIFO) usando solo pilas (LIFO).
// Los elementos entran en una pila; al desencolar y estar vacía la de salida, se vuelcan todos de una a otra,
// lo que invierte el orden y deja el primero que entró arriba.
public static class Ejercicio44
{
    public const string Titulo = "Cola con dos pilas";

    public sealed class ColaConPilas<T>
    {
        private readonly Stack<T> entrada = new();
        private readonly Stack<T> salida = new();

        public int Count => entrada.Count + salida.Count;

        public void Encolar(T valor) => entrada.Push(valor);

        public T Desencolar()
        {
            if (salida.Count == 0)
                while (entrada.Count > 0)
                    salida.Push(entrada.Pop());

            if (salida.Count == 0) throw new InvalidOperationException("La cola está vacía.");
            return salida.Pop();
        }
    }

    public static bool Comprobar()
    {
        var cola = new ColaConPilas<int>();
        cola.Encolar(1);
        cola.Encolar(2);
        int primero = cola.Desencolar();
        cola.Encolar(3);
        return primero == 1 && cola.Desencolar() == 2 && cola.Desencolar() == 3 && cola.Count == 0;
    }
}
