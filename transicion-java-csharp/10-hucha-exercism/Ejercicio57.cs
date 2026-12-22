// Ejercicio 57. Pares que suman un objetivo.
// Enunciado: devuelve los índices de dos números distintos cuya suma es el objetivo, o null si no existen.
// Un diccionario recuerda el índice de cada número visto; para cada elemento se busca su complemento ya visto.
public static class Ejercicio57
{
    public const string Titulo = "Pares que suman un objetivo";

    public static (int i, int j)? ParQueSuma(int[] numeros, int objetivo)
    {
        var vistos = new Dictionary<int, int>();
        for (int j = 0; j < numeros.Length; j++)
        {
            if (vistos.TryGetValue(objetivo - numeros[j], out int i)) return (i, j);
            vistos[numeros[j]] = j;
        }
        return null;
    }

    public static bool Comprobar()
    {
        var par = ParQueSuma(new[] { 2, 7, 11, 15 }, 9);
        return par is { i: 0, j: 1 } && ParQueSuma(new[] { 1, 2 }, 10) is null;
    }
}
