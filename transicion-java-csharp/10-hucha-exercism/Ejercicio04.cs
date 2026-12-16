// Ejercicio 04. Isograma.
// Enunciado: un isograma es una palabra sin letras repetidas. No distingue mayúsculas
// y se ignoran los caracteres que no son letras (guiones, espacios).
// Un HashSet<char> guarda las letras vistas: Add devuelve false si la letra ya estaba.
public static class Ejercicio04
{
    public const string Titulo = "Isograma";

    public static bool EsIsograma(string texto)
    {
        var vistas = new HashSet<char>();
        foreach (char c in texto.ToLowerInvariant())
        {
            if (!char.IsLetter(c)) continue;
            if (!vistas.Add(c)) return false;
        }
        return true;
    }

    public static bool Comprobar() =>
        EsIsograma("murciélago") && !EsIsograma("programa");
}
