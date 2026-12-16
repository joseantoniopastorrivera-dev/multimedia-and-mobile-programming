// Ejercicio 25. Cifrado César.
// Enunciado: desplaza cada letra del abecedario tantas posiciones como indique la clave, manteniendo mayúsculas.
// El módulo 26 se corrige sumando 26 antes de volver a tomarlo, porque la clave puede ser negativa.
public static class Ejercicio25
{
    public const string Titulo = "Cifrado César";

    public static string Cifrar(string texto, int desplazamiento)
    {
        var sb = new System.Text.StringBuilder(texto.Length);
        foreach (char c in texto)
        {
            if (c >= 'A' && c <= 'Z')
                sb.Append((char)('A' + ((c - 'A' + desplazamiento) % 26 + 26) % 26));
            else if (c >= 'a' && c <= 'z')
                sb.Append((char)('a' + ((c - 'a' + desplazamiento) % 26 + 26) % 26));
            else
                sb.Append(c);
        }
        return sb.ToString();
    }

    public static bool Comprobar() =>
        Cifrar("Hola, Mundo!", 3) == "Krod, Pxqgr!" && Cifrar("Krod", -3) == "Hola";
}
