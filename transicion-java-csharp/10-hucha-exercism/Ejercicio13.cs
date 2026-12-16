// Ejercicio 13. Contar nucleótidos.
// Enunciado: cuenta cuántas veces aparece cada nucleótido (A, C, G, T) en una cadena de ADN.
// Un Dictionary inicializado a cero cuenta cada letra; una letra desconocida lanza una excepción.
public static class Ejercicio13
{
    public const string Titulo = "Contar nucleótidos";

    public static Dictionary<char, int> Contar(string adn)
    {
        var cuenta = new Dictionary<char, int> { ['A'] = 0, ['C'] = 0, ['G'] = 0, ['T'] = 0 };
        foreach (char c in adn)
        {
            if (!cuenta.ContainsKey(c))
                throw new ArgumentException($"Nucleótido no válido: {c}");
            cuenta[c]++;
        }
        return cuenta;
    }

    public static bool Comprobar()
    {
        var r = Contar("GATTACA");
        return r['A'] == 3 && r['T'] == 2 && r['G'] == 1 && r['C'] == 1;
    }
}
