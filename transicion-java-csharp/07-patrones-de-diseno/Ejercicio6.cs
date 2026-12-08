// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 6. Factory: crear enemigos a partir de la descripción de un nivel.
// Enunciado: un nivel se describe con texto, una oleada por línea: "tipo cantidad" (por ejemplo "orco 3").
//  - FabricaEnemigos guarda un registro tipo -> función que crea el enemigo (Dictionary<string, Func<IEnemigo>>);
//  - Crear(tipo) devuelve un enemigo nuevo, o lanza ArgumentException si el tipo no existe;
//  - Registrar(tipo, creador) permite añadir tipos nuevos sin modificar la fábrica (por ejemplo, desde un mod);
//  - CargarNivel(texto) crea todas las oleadas e informa de las líneas con errores en vez de pararse.
// El código que usa la fábrica solo conoce la interfaz IEnemigo, nunca las clases concretas.

class Ejercicio6
{
    public const string Titulo = "Factory: enemigos creados desde texto";

    interface IEnemigo
    {
        string Nombre { get; }
        int Vida { get; }
        int Dano { get; }
    }

    // Records: en Golem(int Nivel) el constructor y la propiedad Nivel se generan solos
    record Orco() : IEnemigo { public string Nombre => "Orco"; public int Vida => 30; public int Dano => 8; }
    record Murcielago() : IEnemigo { public string Nombre => "Murciélago"; public int Vida => 8; public int Dano => 2; }
    record Golem(int Nivel) : IEnemigo
    {
        public string Nombre => $"Gólem nv. {Nivel}";
        public int Vida => 50 * Nivel;
        public int Dano => 5 + 3 * Nivel;
    }

    class FabricaEnemigos
    {
        // Las claves no distinguen mayúsculas: "Orco", "ORCO" y "orco" son el mismo tipo
        readonly Dictionary<string, Func<IEnemigo>> creadores = new(StringComparer.OrdinalIgnoreCase)
        {
            ["orco"] = () => new Orco(),
            ["murcielago"] = () => new Murcielago(),
            ["golem"] = () => new Golem(1),
        };

        public void Registrar(string tipo, Func<IEnemigo> creador) => creadores[tipo] = creador;

        public IEnemigo Crear(string tipo) =>
            creadores.TryGetValue(tipo, out var creador)
                ? creador()
                : throw new ArgumentException($"Tipo de enemigo desconocido: {tipo}", nameof(tipo));

        public (List<IEnemigo> Enemigos, List<string> Errores) CargarNivel(string texto)
        {
            var enemigos = new List<IEnemigo>();
            var errores = new List<string>();
            // Split con varias opciones a la vez: el operador | combina valores de un enum de banderas
            string[] lineas = texto.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            for (int i = 0; i < lineas.Length; i++)
            {
                string[] partes = lineas[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length != 2 || !int.TryParse(partes[1], out int cantidad) || cantidad <= 0)
                {
                    errores.Add($"Línea {i + 1}: formato incorrecto «{lineas[i]}»");
                    continue;
                }
                try
                {
                    for (int n = 0; n < cantidad; n++)
                    {
                        enemigos.Add(Crear(partes[0]));
                    }
                }
                catch (ArgumentException e)
                {
                    errores.Add($"Línea {i + 1}: {e.Message.Split(" (")[0]}");     // Quitamos el "(Parameter 'tipo')"
                }
            }
            return (enemigos, errores);
        }
    }

    public static void Ejecutar()
    {
        var fabrica = new FabricaEnemigos();
        // Un "mod" añade un tipo nuevo: un gólem de nivel 3, sin tocar el código de la fábrica
        fabrica.Registrar("golem-jefe", () => new Golem(3));

        // \r\n y espacios de más para comprobar que el texto se limpia bien
        string nivel = "orco 3\r\n  MURCIELAGO 5 \n\ndragon 1\ngolem-jefe 1\norco tres\n";
        var (enemigos, errores) = fabrica.CargarNivel(nivel);

        // GroupBy agrupa por nombre y Count cuenta cada grupo
        foreach (var grupo in enemigos.GroupBy(e => e.Nombre))
        {
            Console.WriteLine($"  {grupo.Count()} x {grupo.Key} (vida {grupo.First().Vida}, daño {grupo.First().Dano})");
        }
        foreach (string error in errores)
        {
            Console.WriteLine($"  ERROR {error}");
        }

        MenuEjercicios.Comprobar(enemigos.Count == 9, "Se crean 9 enemigos: 3 orcos, 5 murciélagos y 1 gólem jefe");
        MenuEjercicios.Comprobar(enemigos.Count(e => e is Murcielago) == 5, "Las mayúsculas y los espacios no impiden reconocer el tipo");
        MenuEjercicios.Comprobar(enemigos.OfType<Golem>().Single().Vida == 150, "El tipo registrado por el mod crea un gólem de nivel 3");
        MenuEjercicios.Comprobar(errores.Count == 2 && errores[0].Contains("dragon") && errores[1].Contains("orco tres"), "Se informan las 2 líneas con errores y se sigue cargando");
        MenuEjercicios.Comprobar(!ReferenceEquals(fabrica.Crear("orco"), fabrica.Crear("orco")), "Cada llamada a Crear devuelve un objeto nuevo");
    }
}
