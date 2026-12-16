// Ejercicio 05. Pangrama.
// Enunciado: un pangrama contiene todas las letras del abecedario inglés al menos una vez.
// Enumerable.Range genera los códigos de 'a' a 'z' y All comprueba que cada uno aparece en el texto.
public static class Ejercicio05
{
    public const string Titulo = "Pangrama";

    public static bool EsPangrama(string texto)
    {
        string minusculas = texto.ToLowerInvariant();
        return Enumerable.Range('a', 'z' - 'a' + 1).All(c => minusculas.Contains((char)c));
    }

    public static bool Comprobar() =>
        EsPangrama("The quick brown fox jumps over the lazy dog") && !EsPangrama("hola mundo");
}
