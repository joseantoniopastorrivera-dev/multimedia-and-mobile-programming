// Ejercicio 48. Máximo y su posición.
// Enunciado: devuelve el valor más alto de la lista y la primera posición en la que aparece.
// Un recorrido guarda el índice del mayor visto; solo se reemplaza con un valor estrictamente mayor.
public static class Ejercicio48
{
    public const string Titulo = "Máximo y su posición";

    public static (int valor, int posicion) Maximo(IReadOnlyList<int> datos)
    {
        if (datos.Count == 0) throw new InvalidOperationException("La lista está vacía.");

        int pos = 0;
        for (int i = 1; i < datos.Count; i++)
            if (datos[i] > datos[pos]) pos = i;
        return (datos[pos], pos);
    }

    public static bool Comprobar() =>
        Maximo(new[] { 3, 9, 2, 9 }) == (9, 1) && Maximo(new[] { -5 }) == (-5, 0);
}
