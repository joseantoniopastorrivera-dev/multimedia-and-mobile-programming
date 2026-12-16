// Ejercicio 29. Búsqueda binaria.
// Enunciado: en una lista ordenada, devuelve la posición de un valor o −1 si no está.
// Se compara con el elemento central y se descarta la mitad donde no puede estar el valor.
// El punto medio se calcula como izq + (der − izq) / 2 para evitar desbordamiento.
public static class Ejercicio29
{
    public const string Titulo = "Búsqueda binaria";

    public static int BuscarBinaria(int[] ordenado, int objetivo)
    {
        int izq = 0, der = ordenado.Length - 1;
        while (izq <= der)
        {
            int medio = izq + (der - izq) / 2;
            if (ordenado[medio] == objetivo) return medio;

            if (ordenado[medio] < objetivo) izq = medio + 1;
            else der = medio - 1;
        }
        return -1;
    }

    public static bool Comprobar() =>
        BuscarBinaria(new[] { 1, 3, 5, 7, 9 }, 7) == 3
        && BuscarBinaria(new[] { 1, 3, 5, 7, 9 }, 4) == -1
        && BuscarBinaria(new int[0], 1) == -1;
}
