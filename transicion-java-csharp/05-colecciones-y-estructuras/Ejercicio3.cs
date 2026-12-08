// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 3. Logros con HashSet<T> y operaciones de conjuntos.
// Enunciado: cada jugador tiene un HashSet<string> con los logros que ha desbloqueado. Calcula:
//  - los logros que tienen los dos jugadores (intersección);
//  - los que tiene al menos uno (unión);
//  - los que le faltan a un jugador respecto al catálogo completo (diferencia);
//  - si un jugador tiene todos los de una categoría (subconjunto).
// Además, desbloquear un logro repetido no debe duplicarlo: Add devuelve false.
// Un HashSet no guarda orden ni repetidos y busca en tiempo constante, como HashSet de Java.
// Los métodos que acaban en "With" (UnionWith, IntersectWith...) modifican el propio conjunto,
// por eso trabajamos sobre copias.

class Ejercicio3
{
    public const string Titulo = "HashSet<T>: logros y operaciones de conjuntos";

    static readonly HashSet<string> Catalogo = new()
    {
        "Primer salto", "Cien monedas", "Jefe final", "Sin daño", "Speedrun", "Coleccionista",
    };

    // Ordenamos solo para mostrar: un HashSet no garantiza ningún orden
    static string Mostrar(IEnumerable<string> logros) => string.Join(", ", logros.Order());

    public static void Ejecutar()
    {
        // StringComparer.OrdinalIgnoreCase hace que "jefe final" y "Jefe final" cuenten como el mismo
        var ana = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Primer salto", "Cien monedas", "Jefe final" };
        var luis = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Primer salto", "Speedrun", "Sin daño" };

        bool nuevo = ana.Add("Coleccionista");
        bool repetido = ana.Add("jefe final");
        MenuEjercicios.Comprobar(nuevo && !repetido, "Add devuelve true con un logro nuevo y false con uno repetido");
        MenuEjercicios.Comprobar(ana.Count == 4, "Ana tiene 4 logros (el repetido no cuenta)");

        var comunes = new HashSet<string>(ana, StringComparer.OrdinalIgnoreCase);
        comunes.IntersectWith(luis);
        Console.WriteLine($"Comunes: {Mostrar(comunes)}");
        MenuEjercicios.Comprobar(comunes.SetEquals(new[] { "Primer salto" }), "Solo comparten «Primer salto»");

        var alguno = new HashSet<string>(ana, StringComparer.OrdinalIgnoreCase);
        alguno.UnionWith(luis);
        Console.WriteLine($"Entre los dos: {Mostrar(alguno)}");
        MenuEjercicios.Comprobar(alguno.SetEquals(Catalogo), "Entre los dos tienen el catálogo completo");

        var faltanLuis = new HashSet<string>(Catalogo);
        faltanLuis.ExceptWith(luis);
        Console.WriteLine($"A Luis le faltan: {Mostrar(faltanLuis)}");
        MenuEjercicios.Comprobar(faltanLuis.Count == 3 && faltanLuis.Contains("Jefe final"), "A Luis le faltan 3 logros, entre ellos «Jefe final»");

        // Los que tiene uno u otro, pero no los dos: diferencia simétrica
        var exclusivos = new HashSet<string>(ana, StringComparer.OrdinalIgnoreCase);
        exclusivos.SymmetricExceptWith(luis);
        MenuEjercicios.Comprobar(exclusivos.Count == 5, "5 logros son exclusivos de uno de los dos");

        var habilidad = new HashSet<string> { "Sin daño", "Speedrun" };
        MenuEjercicios.Comprobar(habilidad.IsSubsetOf(luis) && !habilidad.IsSubsetOf(ana), "Luis tiene todos los logros de habilidad y Ana no");
        MenuEjercicios.Comprobar(!ana.Overlaps(habilidad), "Ana no tiene ningún logro de habilidad (Overlaps es false)");
    }
}
