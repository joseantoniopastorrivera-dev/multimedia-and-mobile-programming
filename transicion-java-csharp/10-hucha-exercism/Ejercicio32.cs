// Ejercicio 32. Clasificación de triángulos.
// Enunciado: según sus lados, un triángulo es "Equilátero" (tres iguales), "Isósceles" (dos iguales) o "Escaleno".
// Es válido solo si todos los lados son positivos y la suma de los dos menores supera al mayor.
// Ordenar los lados deja el menor y los dos menores a la vista sin escribir varias comparaciones.
public static class Ejercicio32
{
    public const string Titulo = "Clasificación de triángulos";

    public static string Clasificar(int a, int b, int c)
    {
        int[] lados = { a, b, c };
        Array.Sort(lados);
        if (lados[0] <= 0 || lados[0] + lados[1] <= lados[2]) return "No válido";

        if (a == b && b == c) return "Equilátero";
        if (a == b || b == c || a == c) return "Isósceles";
        return "Escaleno";
    }

    public static bool Comprobar() =>
        Clasificar(2, 2, 2) == "Equilátero"
        && Clasificar(2, 2, 3) == "Isósceles"
        && Clasificar(3, 4, 5) == "Escaleno"
        && Clasificar(1, 1, 3) == "No válido";
}
