// Ejercicio 43. Pila con mínimo.
// Enunciado: una pila que, además de apilar y desapilar, devuelve el mínimo en tiempo constante.
// Una segunda pila guarda el mínimo vigente en cada nivel: al desapilar, el mínimo anterior vuelve a estar disponible.
public static class Ejercicio43
{
    public const string Titulo = "Pila con mínimo";

    public sealed class PilaConMinimo
    {
        private readonly Stack<int> datos = new();
        private readonly Stack<int> minimos = new();

        public void Apilar(int valor)
        {
            datos.Push(valor);
            minimos.Push(minimos.Count == 0 ? valor : Math.Min(valor, minimos.Peek()));
        }

        public int Desapilar()
        {
            minimos.Pop();
            return datos.Pop();
        }

        public int Minimo => minimos.Peek();
    }

    public static bool Comprobar()
    {
        var pila = new PilaConMinimo();
        pila.Apilar(5);
        pila.Apilar(2);
        pila.Apilar(7);
        bool tras3 = pila.Minimo == 2;
        pila.Desapilar();
        pila.Desapilar();
        return tras3 && pila.Minimo == 5;
    }
}
