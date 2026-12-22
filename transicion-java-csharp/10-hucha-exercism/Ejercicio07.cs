// Ejercicio 07. Transcripción de ADN a ARN.
// Enunciado: cada nucleótido del ADN se cambia por su complementario en ARN: G→C, C→G, T→A, A→U.
// Un switch expression asigna el carácter; cualquier otro carácter lanza una excepción.
public static class Ejercicio07
{
    public const string Titulo = "Transcripción de ADN a ARN";

    public static string AArn(string adn)
    {
        var sb = new System.Text.StringBuilder(adn.Length);
        foreach (char c in adn)
        {
            sb.Append(c switch
            {
                'G' => 'C',
                'C' => 'G',
                'T' => 'A',
                'A' => 'U',
                _ => throw new ArgumentException($"Nucleótido no válido: {c}")
            });
        }
        return sb.ToString();
    }

    public static bool Comprobar() =>
        AArn("ACGTGGTCTTAA") == "UGCACCAGAAUU" && AArn("") == "";
}
