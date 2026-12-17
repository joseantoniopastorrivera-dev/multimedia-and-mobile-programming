// Ejercicio 47. Tabla de multiplicar.
// Enunciado: devuelve las líneas de la tabla de un número, del 1 hasta el límite, separadas por saltos de línea.
// Una consulta LINQ genera cada línea y string.Join las une con "\n".
public static class Ejercicio47
{
    public const string Titulo = "Tabla de multiplicar";

    public static string Tabla(int n, int hasta = 10)
    {
        var lineas = Enumerable.Range(1, hasta).Select(i => $"{n} x {i} = {n * i}");
        return string.Join("\n", lineas);
    }

    public static bool Comprobar() =>
        Tabla(3, 2) == "3 x 1 = 3\n3 x 2 = 6" && Tabla(7).Split('\n').Length == 10;
}
