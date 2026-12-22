// Ejercicio 52. Agrupar por longitud.
// Enunciado: reúne las palabras en un diccionario cuya clave es su longitud.
// GroupBy crea los grupos y ToDictionary convierte cada grupo en una lista asociada a su longitud.
public static class Ejercicio52
{
    public const string Titulo = "Agrupar por longitud";

    public static Dictionary<int, List<string>> AgruparPorLongitud(IEnumerable<string> palabras) =>
        palabras.GroupBy(p => p.Length).ToDictionary(g => g.Key, g => g.ToList());

    public static bool Comprobar()
    {
        var grupos = AgruparPorLongitud(new[] { "a", "bb", "cc", "d" });
        return grupos[1].SequenceEqual(new[] { "a", "d" }) && grupos[2].SequenceEqual(new[] { "bb", "cc" });
    }
}
