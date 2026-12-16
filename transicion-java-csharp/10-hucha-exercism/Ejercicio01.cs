// Ejercicio 01. Dos por uno.
// Enunciado: devuelve la frase "One for X, one for me." Si no se pasa nombre, X es "you".
// Un parámetro opcional (string? = null) permite llamar sin argumento; el operador ?? elige el valor de respaldo.
public static class Ejercicio01
{
    public const string Titulo = "Dos por uno";

    public static string DosPorUno(string? nombre = null) =>
        $"One for {(nombre ?? "you")}, one for me.";

    public static bool Comprobar() =>
        DosPorUno("Alice") == "One for Alice, one for me."
        && DosPorUno() == "One for you, one for me.";
}
