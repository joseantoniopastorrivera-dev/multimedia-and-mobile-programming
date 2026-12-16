using System.Reflection;

// Runs every exercise in this project: any type named Ejercicio<N> with a public static Comprobar() method.
// A new exercise needs no change here, so each exercise can be added in its own pull request.
var tipos = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t.Name.StartsWith("Ejercicio") && t.GetMethod("Comprobar", BindingFlags.Public | BindingFlags.Static) is not null)
    .OrderBy(t => int.Parse(t.Name["Ejercicio".Length..]))
    .ToList();

int superados = 0;
foreach (var tipo in tipos)
{
    // The title is a public constant of each exercise class; fall back to the class name if missing.
    string titulo = tipo.GetField("Titulo")?.GetValue(null) as string ?? tipo.Name;
    bool ok = (bool)tipo.GetMethod("Comprobar", BindingFlags.Public | BindingFlags.Static)!.Invoke(null, null)!;
    Console.WriteLine($"{(ok ? "OK   " : "FALLO")} {tipo.Name}: {titulo}");
    if (ok) superados++;
}

Console.WriteLine($"{superados}/{tipos.Count} ejercicios superados.");
return superados == tipos.Count ? 0 : 1;
