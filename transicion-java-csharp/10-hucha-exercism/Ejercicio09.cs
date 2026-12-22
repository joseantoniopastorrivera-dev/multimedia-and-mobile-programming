// Ejercicio 09. Bob el adivino.
// Enunciado: Bob responde según lo que le dicen. Silencio: "Fine. Be that way!".
// Grito (solo mayúsculas con letras): "Whoa, chill out!". Pregunta: "Sure.".
// Grito y pregunta a la vez: "Calm down, I know what I'm doing!". Cualquier otra cosa: "Whatever.".
// Se decide con dos booleanos y las comprobaciones van de más a menos específica.
public static class Ejercicio09
{
    public const string Titulo = "Bob el adivino";

    public static string Responder(string frase)
    {
        string limpia = frase.Trim();
        if (limpia.Length == 0) return "Fine. Be that way!";

        bool pregunta = limpia.EndsWith('?');
        bool grita = limpia.Any(c => char.IsLetter(c)) && limpia.ToUpperInvariant() == limpia;

        if (grita && pregunta) return "Calm down, I know what I'm doing!";
        if (grita) return "Whoa, chill out!";
        if (pregunta) return "Sure.";
        return "Whatever.";
    }

    public static bool Comprobar() =>
        Responder("Hi") == "Whatever."
        && Responder("Does this work?") == "Sure."
        && Responder("WATCH OUT!") == "Whoa, chill out!"
        && Responder("WHAT?") == "Calm down, I know what I'm doing!"
        && Responder("   ") == "Fine. Be that way!";
}
