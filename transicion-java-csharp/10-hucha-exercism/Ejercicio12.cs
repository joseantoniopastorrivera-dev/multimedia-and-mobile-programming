// Ejercicio 12. Acrónimo.
// Enunciado: forma el acrónimo con la primera letra de cada palabra, en mayúsculas.
// Los espacios, guiones y guiones bajos separan palabras; RemoveEmptyEntries evita palabras vacías.
public static class Ejercicio12
{
    public const string Titulo = "Acrónimo";

    public static string Acronimo(string frase)
    {
        string[] palabras = frase.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(palabras.Select(p => char.ToUpperInvariant(p[0])));
    }

    public static bool Comprobar() =>
        Acronimo("Portable Network Graphics") == "PNG"
        && Acronimo("Complementary metal-oxide semiconductor") == "CMOS";
}
