// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 4. Expresiones regulares: nombres de jugador y comandos de chat.
// Enunciado: usa la clase Regex para:
//  - validar nombres de jugador: de 3 a 12 caracteres, empieza por letra, solo letras (con tildes y ñ),
//    números y guion bajo;
//  - reconocer comandos de chat como "/give espada 3" o "/tp 10 -4" y extraer sus partes con grupos con nombre;
//  - censurar palabras prohibidas sin importar mayúsculas, sustituyéndolas por asteriscos.
// Una regex se escribe en una cadena literal @"..." para no duplicar las barras invertidas.
// [GeneratedRegex] hace que el compilador genere el código de la regex: más rápida y revisada al compilar.

using System.Text.RegularExpressions;

// partial: el compilador completa esta clase con el código generado para los métodos [GeneratedRegex]
partial class Ejercicio4
{
    public const string Titulo = "Regex: validar nombres y leer comandos de chat";

    // ^ y $ obligan a que toda la cadena encaje, no solo un trozo. \p{L} es cualquier letra Unicode
    [GeneratedRegex(@"^\p{L}[\p{L}0-9_]{2,11}$")]
    private static partial Regex NombreValido();

    // (?<nombre>...) crea un grupo con nombre; \s+ son uno o más espacios; -? es un signo opcional
    [GeneratedRegex(@"^/(?<comando>give|tp)\s+(?<args>.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex Comando();

    [GeneratedRegex(@"^(?<objeto>\p{L}+)\s+(?<cantidad>\d{1,3})$")]
    private static partial Regex ArgsGive();

    [GeneratedRegex(@"^(?<x>-?\d+)\s+(?<y>-?\d+)$")]
    private static partial Regex ArgsTp();

    // \b marca el límite de una palabra: no censura "tontorrón" si se busca solo la palabra "tonto"
    [GeneratedRegex(@"\b(tonto|noob)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Prohibidas();

    static string Interpretar(string linea)
    {
        Match m = Comando().Match(linea.Trim());
        if (!m.Success)
        {
            return "no es un comando";
        }
        string args = m.Groups["args"].Value;
        switch (m.Groups["comando"].Value.ToLowerInvariant())
        {
            case "give":
                Match g = ArgsGive().Match(args);
                return g.Success ? $"dar {g.Groups["cantidad"].Value} x {g.Groups["objeto"].Value}" : "uso: /give objeto cantidad";
            default:
                Match t = ArgsTp().Match(args);
                return t.Success ? $"ir a ({t.Groups["x"].Value}, {t.Groups["y"].Value})" : "uso: /tp x y";
        }
    }

    // Regex.Replace con una función: cada palabra encontrada se cambia por tantos * como letras tenga
    static string Censurar(string texto) => Prohibidas().Replace(texto, m => new string('*', m.Length));

    public static void Ejecutar()
    {
        string[] validos = { "Ana", "Señor_Ñu", "Jugador_99", "Árbol" };
        string[] invalidos = { "Al", "9Lives", "Nombre-Con-Guion", "Demasiado_largo", "con espacio" };
        MenuEjercicios.Comprobar(validos.All(n => NombreValido().IsMatch(n)), "Acepta nombres correctos, también con tildes y ñ");
        MenuEjercicios.Comprobar(invalidos.All(n => !NombreValido().IsMatch(n)), "Rechaza nombres cortos, largos, con guion, espacios o que empiezan por número");

        string[] chat = { "/give espada 3", "/TP 10 -4", "/give espada muchas", "/tp 5", "hola a todos" };
        var respuestas = chat.Select(Interpretar).ToList();
        for (int i = 0; i < chat.Length; i++)
        {
            Console.WriteLine($"  {chat[i],-22} -> {respuestas[i]}");
        }
        MenuEjercicios.Comprobar(respuestas[0] == "dar 3 x espada", "/give extrae objeto y cantidad");
        MenuEjercicios.Comprobar(respuestas[1] == "ir a (10, -4)", "/TP funciona en mayúsculas y con coordenadas negativas");
        MenuEjercicios.Comprobar(respuestas[2].StartsWith("uso:") && respuestas[3].StartsWith("uso:"), "Con argumentos incorrectos muestra la ayuda");
        MenuEjercicios.Comprobar(respuestas[4] == "no es un comando", "Un mensaje normal no es un comando");

        string mensaje = "Eres un NOOB y un tonto, menudo tontorrón";
        string censurado = Censurar(mensaje);
        Console.WriteLine($"  {censurado}");
        MenuEjercicios.Comprobar(censurado == "Eres un **** y un *****, menudo tontorrón", "Censura las palabras prohibidas pero no «tontorrón»");
    }
}
