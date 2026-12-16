// Ejercicio 19. Conversión a binario.
// Enunciado: escribe un entero no negativo en base 2 sin usar Convert.ToString.
// Se divide entre 2 y cada resto se inserta al principio del texto, porque salen del bit menos significativo.
public static class Ejercicio19
{
    public const string Titulo = "Conversión a binario";

    public static string Binario(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (n == 0) return "0";

        var sb = new System.Text.StringBuilder();
        for (int x = n; x > 0; x /= 2)
            sb.Insert(0, x % 2);
        return sb.ToString();
    }

    public static bool Comprobar() =>
        Binario(0) == "0" && Binario(5) == "101" && Binario(1024) == "10000000000";
}
