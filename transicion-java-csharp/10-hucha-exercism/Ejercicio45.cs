// Ejercicio 45. Contar palabras.
// Enunciado: cuenta cuántas veces aparece cada palabra, sin distinguir mayúsculas ni signos de puntuación.
// Se separa por espacios y signos, se pasa a minúsculas y un Dictionary suma uno por cada aparición.
public static class Ejercicio45
{
    public const string Titulo = "Contar palabras";

    public static Dictionary<string, int> ContarPalabras(string texto)
    {
        var cuenta = new Dictionary<string, int>();
        char[] separadores = { ' ', '\t', '\n', ',', '.', '!', '?' };
        foreach (string palabra in texto.ToLowerInvariant().Split(separadores, StringSplitOptions.RemoveEmptyEntries))
            cuenta[palabra] = cuenta.GetValueOrDefault(palabra) + 1;
        return cuenta;
    }

    public static bool Comprobar()
    {
        var c = ContarPalabras("Uno dos, uno. Tres!");
        return c["uno"] == 2 && c["dos"] == 1 && c.Count == 3;
    }
}
