// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 2. Partida en JSON con System.Text.Json.
// Enunciado: guarda una partida más compleja (jugador, posición, inventario con cantidades y
// misiones completadas) en JSON:
//  - JsonSerializer.Serialize convierte el objeto en texto, con sangría y nombres en camelCase;
//  - JsonSerializer.Deserialize lo convierte de vuelta en objetos;
//  - comprueba que lo cargado coincide con lo guardado;
//  - un JSON roto lanza JsonException: captúrala y devuelve null en vez de cerrar el juego.
// System.Text.Json viene con .NET, sin instalar nada (en Java haría falta una biblioteca como Gson o Jackson).
// Unity tiene JsonUtility, más limitado: no serializa diccionarios.

using System.Text.Json;

class Ejercicio2
{
    public const string Titulo = "System.Text.Json: guardar la partida en JSON";

    // Clases con propiedades { get; set; }: el serializador las rellena al leer
    class Partida
    {
        public string Jugador { get; set; } = "";
        public int Nivel { get; set; }
        public float[] Posicion { get; set; } = Array.Empty<float>();
        public Dictionary<string, int> Inventario { get; set; } = new();
        public List<string> Misiones { get; set; } = new();
    }

    static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,                                   // Con saltos de línea y sangría, legible
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,      // Jugador -> "jugador", como es costumbre en JSON
    };

    static Partida? Leer(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<Partida>(json, Opciones);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static void Ejecutar()
    {
        var partida = new Partida
        {
            Jugador = "Ana",
            Nivel = 7,
            Posicion = new[] { 12.5f, -3f },
            Inventario = new() { ["poción"] = 3, ["llave"] = 1 },
            Misiones = new() { "El bosque", "La cueva" },
        };

        string json = JsonSerializer.Serialize(partida, Opciones);
        Console.WriteLine(json);

        MenuEjercicios.Comprobar(json.Contains("\"jugador\": \"Ana\"") && json.Contains("\"nivel\": 7"), "Las propiedades salen en camelCase");
        // Por defecto el serializador escapa los caracteres no ASCII: "poción" se escribe con ó
        MenuEjercicios.Comprobar(json.Contains("poci\\u00F3n"), "Las tildes se escapan como \\u00F3 (opción por defecto)");

        Partida? cargada = Leer(json);
        MenuEjercicios.Comprobar(cargada != null, "El JSON se vuelve a leer sin errores");
        if (cargada == null)
        {
            return;
        }
        MenuEjercicios.Comprobar(cargada.Jugador == "Ana" && cargada.Nivel == 7, "Nombre y nivel coinciden");
        MenuEjercicios.Comprobar(cargada.Posicion.SequenceEqual(partida.Posicion), "La posición coincide");
        MenuEjercicios.Comprobar(cargada.Inventario["poción"] == 3 && cargada.Inventario.Count == 2, "El diccionario del inventario coincide");
        MenuEjercicios.Comprobar(cargada.Misiones.SequenceEqual(partida.Misiones), "Las misiones coinciden y en el mismo orden");

        MenuEjercicios.Comprobar(Leer("{ \"jugador\": \"Ana\", ") == null, "Un JSON cortado devuelve null en lugar de romper el juego");

        // Un campo que falta toma el valor por defecto de la clase
        Partida? incompleta = Leer("{ \"jugador\": \"Luis\" }");
        MenuEjercicios.Comprobar(incompleta != null && incompleta.Nivel == 0 && incompleta.Misiones.Count == 0, "Los campos que faltan se quedan con su valor por defecto");
    }
}
