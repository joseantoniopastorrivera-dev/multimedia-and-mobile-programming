// Ejercicio 53. Codificación por repeticiones.
// Enunciado: sustituye cada grupo de caracteres iguales seguidos por su cantidad y el carácter. "AAABBC" → "3A2B1C".
// Un índice i marca el inicio del grupo y un índice j avanza mientras el carácter se repita.
public static class Ejercicio53
{
    public const string Titulo = "Codificación por repeticiones";

    public static string Codificar(string texto)
    {
        var sb = new System.Text.StringBuilder();
        int i = 0;
        while (i < texto.Length)
        {
            int j = i;
            while (j < texto.Length && texto[j] == texto[i]) j++;
            sb.Append(j - i).Append(texto[i]);
            i = j;
        }
        return sb.ToString();
    }

    public static bool Comprobar() =>
        Codificar("AAABBC") == "3A2B1C" && Codificar("") == "";
}
