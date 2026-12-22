// Ejercicio 39. Invertir una lista en sitio.
// Enunciado: invierte los elementos de la lista sin crear otra. Un puntero desde el inicio y otro desde el final
// intercambian sus elementos hasta cruzarse. Funciona con cualquier tipo, por eso es genérica.
public static class Ejercicio39
{
    public const string Titulo = "Invertir una lista en sitio";

    public static void InvertirEnSitio<T>(IList<T> lista)
    {
        for (int i = 0, j = lista.Count - 1; i < j; i++, j--)
            (lista[i], lista[j]) = (lista[j], lista[i]);
    }

    public static bool Comprobar()
    {
        var par = new List<int> { 1, 2, 3, 4 };
        InvertirEnSitio(par);
        var impar = new List<int> { 1, 2, 3 };
        InvertirEnSitio(impar);
        return par.SequenceEqual(new[] { 4, 3, 2, 1 }) && impar.SequenceEqual(new[] { 3, 2, 1 });
    }
}
