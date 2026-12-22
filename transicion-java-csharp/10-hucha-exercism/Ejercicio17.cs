// Ejercicio 17. Palíndromo.
// Enunciado: un texto es palíndromo si se lee igual al derecho y al revés,
// sin contar mayúsculas, espacios ni signos de puntuación.
// Se conservan solo letras y dígitos en minúscula y se comparan los extremos hacia dentro.
public static class Ejercicio17
{
    public const string Titulo = "Palíndromo";

    public static bool EsPalindromo(string texto)
    {
        char[] limpio = texto
            .Where(c => char.IsLetterOrDigit(c))
            .Select(c => char.ToLowerInvariant(c))
            .ToArray();

        for (int i = 0, j = limpio.Length - 1; i < j; i++, j--)
            if (limpio[i] != limpio[j]) return false;
        return true;
    }

    public static bool Comprobar() =>
        EsPalindromo("Anita lava la tina") && !EsPalindromo("hola");
}
