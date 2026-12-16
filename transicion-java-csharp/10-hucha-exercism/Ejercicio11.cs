// Ejercicio 11. Números de Armstrong.
// Enunciado: un número es de Armstrong si es igual a la suma de sus dígitos elevados
// a la cantidad de dígitos. Ejemplo: 153 = 1³ + 5³ + 3³.
// Se cuentan los dígitos con ToString() y se acumulan las potencias como long.
public static class Ejercicio11
{
    public const string Titulo = "Números de Armstrong";

    public static bool EsArmstrong(int n)
    {
        string digitos = n.ToString();
        int cantidad = digitos.Length;
        long suma = 0;
        foreach (char c in digitos)
            suma += (long)Math.Pow(c - '0', cantidad);
        return suma == n;
    }

    public static bool Comprobar() =>
        EsArmstrong(153) && EsArmstrong(9474) && !EsArmstrong(154);
}
