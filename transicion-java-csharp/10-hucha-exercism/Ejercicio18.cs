// Ejercicio 18. Números romanos.
// Enunciado: convierte un entero entre 1 y 3999 a notación romana.
// Una tabla de valores de mayor a menor, incluidos los casos restando (900 = CM), se recorre con un bucle.
public static class Ejercicio18
{
    public const string Titulo = "Números romanos";

    public static string Romano(int n)
    {
        (int valor, string simbolo)[] tabla =
        {
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
            (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
        };

        var sb = new System.Text.StringBuilder();
        foreach (var (valor, simbolo) in tabla)
        {
            while (n >= valor)
            {
                sb.Append(simbolo);
                n -= valor;
            }
        }
        return sb.ToString();
    }

    public static bool Comprobar() =>
        Romano(1994) == "MCMXCIV" && Romano(3) == "III" && Romano(2026) == "MMXXVI";
}
