// Ejercicio 06. Gotas de lluvia.
// Enunciado: si n es múltiplo de 3 añade "Pling", de 5 "Plang" y de 7 "Plong".
// Si no es múltiplo de ninguno, devuelve el número como texto.
// Cada divisor añade su sonido a un StringBuilder; si queda vacío, se usa el número.
public static class Ejercicio06
{
    public const string Titulo = "Gotas de lluvia";

    public static string Sonido(int n)
    {
        var sb = new System.Text.StringBuilder();
        if (n % 3 == 0) sb.Append("Pling");
        if (n % 5 == 0) sb.Append("Plang");
        if (n % 7 == 0) sb.Append("Plong");
        return sb.Length == 0 ? n.ToString() : sb.ToString();
    }

    public static bool Comprobar() =>
        Sonido(28) == "Plong" && Sonido(30) == "PlingPlang" && Sonido(34) == "34";
}
