// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 7. Tipos anulables: int?, ??, ??=, ?. y referencias anulables.
// Enunciado: un perfil de jugador tiene datos que pueden faltar:
//  - MejorTiempo es int? (todavía no ha terminado ningún nivel); HasValue y Value, o mejor el operador ??;
//  - Clan es un objeto que puede ser null: con ?. se lee Clan?.Nombre sin comprobar antes;
//  - ??= asigna solo si la variable es null (inicialización perezosa de una caché);
//  - con <Nullable>enable</Nullable> (activado en el .csproj) el compilador avisa si usamos una
//    referencia que puede ser null sin comprobarla. string? dice "puede ser null"; string, "nunca".
// En Java cualquier objeto puede ser null y no hay ayuda del compilador; Optional<T> se acerca a int?.

class Ejercicio7
{
    public const string Titulo = "Tipos anulables: int?, ??, ??=, ?. y string?";

    class Clan
    {
        public required string Nombre { get; init; }
        public string? Lema { get; init; }      // Un clan puede no tener lema
    }

    class Perfil
    {
        public required string Alias { get; init; }
        public int? MejorTiempo { get; set; }   // int? es Nullable<int>: un int que también puede ser null
        public Clan? Clan { get; set; }
        List<string>? amigos;                   // Se crea solo cuando hace falta

        // ??= solo crea la lista la primera vez
        public List<string> Amigos => amigos ??= new List<string>();
        public bool AmigosCreados => amigos != null;

        public string TextoTiempo() => MejorTiempo.HasValue ? $"{MejorTiempo.Value} s" : "sin tiempo";

        // ?. devuelve null si Clan es null; ?? pone un valor en ese caso
        public string Firma() => $"{Alias} [{Clan?.Nombre ?? "sin clan"}] {Clan?.Lema?.ToUpperInvariant() ?? ""}".TrimEnd();

        public void RegistrarTiempo(int segundos)
        {
            // Si no había tiempo, cualquier tiempo es el mejor. GetValueOrDefault(int.MaxValue) hace lo mismo que ?? int.MaxValue
            if (segundos < (MejorTiempo ?? int.MaxValue))
            {
                MejorTiempo = segundos;
            }
        }
    }

    // El parámetro es string?: el método tiene que contemplar el null
    static int LargoSeguro(string? texto) => texto?.Length ?? 0;

    public static void Ejecutar()
    {
        var nuevo = new Perfil { Alias = "Nova" };
        var veterano = new Perfil { Alias = "Kai", Clan = new Clan { Nombre = "Lobos", Lema = "juntos" } };
        var solitario = new Perfil { Alias = "Rin", Clan = new Clan { Nombre = "Sombras" } };

        foreach (var p in new[] { nuevo, veterano, solitario })
        {
            Console.WriteLine($"  {p.Firma(),-22} mejor tiempo: {p.TextoTiempo()}");
        }

        MenuEjercicios.Comprobar(nuevo.Firma() == "Nova [sin clan]", "Sin clan, ?. y ?? evitan la NullReferenceException");
        MenuEjercicios.Comprobar(veterano.Firma() == "Kai [Lobos] JUNTOS", "Con clan y lema se muestran los dos");
        MenuEjercicios.Comprobar(solitario.Firma() == "Rin [Sombras]", "Con clan pero sin lema, ?. encadenado también funciona");

        MenuEjercicios.Comprobar(!nuevo.MejorTiempo.HasValue && nuevo.TextoTiempo() == "sin tiempo", "Un int? sin valor no es 0: es null");
        nuevo.RegistrarTiempo(95);
        nuevo.RegistrarTiempo(120);
        nuevo.RegistrarTiempo(88);
        MenuEjercicios.Comprobar(nuevo.MejorTiempo == 88, "Se guarda el mejor (menor) de los tiempos registrados");

        MenuEjercicios.Comprobar(!nuevo.AmigosCreados, "La lista de amigos no existe hasta que se pide");
        nuevo.Amigos.Add("Kai");
        nuevo.Amigos.Add("Rin");
        MenuEjercicios.Comprobar(nuevo.AmigosCreados && nuevo.Amigos.Count == 2, "??= la crea una sola vez y conserva lo añadido");

        MenuEjercicios.Comprobar(LargoSeguro(null) == 0 && LargoSeguro("hola") == 4, "Un string? null mide 0 gracias a ?. y ??");

        int? a = null;
        int? b = 5;
        // Las operaciones con un null dan null (se "propaga"), y comparar con null da false
        MenuEjercicios.Comprobar((a + b) == null && !(a > b) && !(a < b), "Sumar con null da null y cualquier comparación con null es false");
    }
}
