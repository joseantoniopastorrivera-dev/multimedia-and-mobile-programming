// Ejercicio 26. Algoritmo de Luhn.
// Enunciado: valida un número de tarjeta. Desde la derecha se duplica una de cada dos cifras;
// si el doble supera 9 se le resta 9. La suma total debe ser múltiplo de 10.
// Los espacios se ignoran y cualquier carácter que no sea dígito invalida el número.
public static class Ejercicio26
{
    public const string Titulo = "Algoritmo de Luhn";

    public static bool EsValido(string numero)
    {
        string limpio = numero.Replace(" ", "");
        if (limpio.Length <= 1 || limpio.Any(c => !char.IsDigit(c))) return false;

        int suma = 0;
        bool doble = false;
        for (int i = limpio.Length - 1; i >= 0; i--)
        {
            int d = limpio[i] - '0';
            if (doble)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            suma += d;
            doble = !doble;
        }
        return suma % 10 == 0;
    }

    public static bool Comprobar() =>
        EsValido("4539 3195 0343 6467") && !EsValido("8273 1232 7352 0569") && !EsValido("0");
}
