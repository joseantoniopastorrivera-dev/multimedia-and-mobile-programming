// Ejercicio 35. Ordenación de burbuja con contador.
// Enunciado: ordena una copia de la lista y cuenta cuántos intercambios hace.
// Cada pasada deja el mayor de los restantes al final; si una pasada no intercambia nada, la lista ya está ordenada.
// Se trabaja sobre una copia para no modificar el array que recibe la función.
public static class Ejercicio35
{
    public const string Titulo = "Ordenación de burbuja con contador";

    public static (int[] ordenado, int intercambios) BurbujaConContador(int[] datos)
    {
        int[] copia = (int[])datos.Clone();
        int intercambios = 0;

        for (int i = 0; i < copia.Length - 1; i++)
        {
            bool huboCambio = false;
            for (int j = 0; j < copia.Length - 1 - i; j++)
            {
                if (copia[j] > copia[j + 1])
                {
                    (copia[j], copia[j + 1]) = (copia[j + 1], copia[j]);
                    intercambios++;
                    huboCambio = true;
                }
            }
            if (!huboCambio) break;
        }
        return (copia, intercambios);
    }

    public static bool Comprobar()
    {
        var (ordenado, intercambios) = BurbujaConContador(new[] { 3, 1, 2 });
        return ordenado.SequenceEqual(new[] { 1, 2, 3 }) && intercambios == 2;
    }
}
