// Ejercicio 14. Diferencia de cuadrados.
// Enunciado: restar la suma de los cuadrados de 1..n del cuadrado de la suma de 1..n.
// Con n = 10: 55² − 385 = 2640. Se usa la suma de enteros, sin potencias en coma flotante.
public static class Ejercicio14
{
    public const string Titulo = "Diferencia de cuadrados";

    public static int DiferenciaCuadrados(int n)
    {
        int suma = Enumerable.Range(1, n).Sum();
        int sumaCuadrados = Enumerable.Range(1, n).Sum(i => i * i);
        return suma * suma - sumaCuadrados;
    }

    public static bool Comprobar() =>
        DiferenciaCuadrados(10) == 2640 && DiferenciaCuadrados(1) == 0;
}
