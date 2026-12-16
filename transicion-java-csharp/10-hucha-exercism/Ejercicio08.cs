// Ejercicio 08. Distancia de Hamming.
// Enunciado: cuenta las posiciones en las que dos cadenas de igual longitud difieren.
// Si las longitudes no coinciden, la función lanza una excepción.
public static class Ejercicio08
{
    public const string Titulo = "Distancia de Hamming";

    public static int Hamming(string a, string b)
    {
        if (a.Length != b.Length)
            throw new ArgumentException("Las cadenas deben tener la misma longitud.");

        int diferencias = 0;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) diferencias++;
        return diferencias;
    }

    public static bool Comprobar()
    {
        bool lanza = false;
        try { Hamming("ab", "abc"); }
        catch (ArgumentException) { lanza = true; }

        return Hamming("GAGCCTACTAACGGGAT", "CATCGTAATGACGGCCT") == 7
            && Hamming("", "") == 0
            && lanza;
    }
}
