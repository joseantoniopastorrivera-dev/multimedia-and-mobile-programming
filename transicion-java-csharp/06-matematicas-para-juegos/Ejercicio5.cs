// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 5. Curvas de Bézier.
// Enunciado: un proyectil teledirigido sigue una curva de Bézier. Escribe:
//  - Cuadratica(p0, p1, p2, t) con la fórmula (1-t)² p0 + 2(1-t)t p1 + t² p2;
//  - Cubica(p0, p1, p2, p3, t) con el algoritmo de De Casteljau (Lerp de Lerp, de forma recursiva);
//  - Longitud(curva, tramos): aproxima la longitud sumando segmentos rectos;
//  - comprueba que la fórmula y De Casteljau dan lo mismo en la curva cuadrática.
// Los puntos de control intermedios "tiran" de la curva pero no se pisan (salvo el primero y el último).
// Se usan en trayectorias, cámaras y en los trazados (paths) de cualquier editor gráfico.

using System.Numerics;

class Ejercicio5
{
    public const string Titulo = "Curvas de Bézier: fórmula y De Casteljau";

    static Vector2 Cuadratica(Vector2 p0, Vector2 p1, Vector2 p2, float t)
    {
        float u = 1f - t;
        return u * u * p0 + 2f * u * t * p1 + t * t * p2;
    }

    // De Casteljau: interpola entre cada par de puntos y repite con los resultados hasta quedarse con uno
    static Vector2 DeCasteljau(IReadOnlyList<Vector2> puntos, float t)
    {
        if (puntos.Count == 1)
        {
            return puntos[0];
        }
        var siguientes = new List<Vector2>();
        for (int i = 0; i < puntos.Count - 1; i++)
        {
            siguientes.Add(Vector2.Lerp(puntos[i], puntos[i + 1], t));
        }
        return DeCasteljau(siguientes, t);
    }

    static Vector2 Cubica(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t) => DeCasteljau(new[] { p0, p1, p2, p3 }, t);

    // Func<float, Vector2> recibe cualquier curva como una función de t
    static float Longitud(Func<float, Vector2> curva, int tramos)
    {
        float total = 0f;
        Vector2 anterior = curva(0f);
        for (int i = 1; i <= tramos; i++)
        {
            Vector2 actual = curva((float)i / tramos);
            total += Vector2.Distance(anterior, actual);
            anterior = actual;
        }
        return total;
    }

    static bool Aprox(Vector2 a, Vector2 b) => Vector2.Distance(a, b) < 0.0001f;

    public static void Ejecutar()
    {
        Vector2 a = new(0, 0), b = new(5, 10), c = new(10, 0);

        for (float t = 0f; t <= 1.001f; t += 0.25f)
        {
            Console.WriteLine($"  t = {t:F2} -> {Cuadratica(a, b, c, t)}");
        }

        MenuEjercicios.Comprobar(Aprox(Cuadratica(a, b, c, 0), a) && Aprox(Cuadratica(a, b, c, 1), c), "La curva empieza en p0 y acaba en p2");
        MenuEjercicios.Comprobar(Aprox(Cuadratica(a, b, c, 0.5f), new Vector2(5, 5)), "En t = 0.5 pasa por (5, 5): a mitad de altura del punto de control");

        bool iguales = Enumerable.Range(0, 11).All(i => Aprox(Cuadratica(a, b, c, i / 10f), DeCasteljau(new[] { a, b, c }, i / 10f)));
        MenuEjercicios.Comprobar(iguales, "La fórmula y De Casteljau dan los mismos puntos");

        // Si los puntos de control están en línea recta, la Bézier cúbica es un segmento
        Vector2 inicio = new(0, 0), fin = new(9, 12);
        float recta = Longitud(t => Cubica(inicio, new Vector2(3, 4), new Vector2(6, 8), fin, t), 50);
        MenuEjercicios.Comprobar(MathF.Abs(recta - 15f) < 0.001f, "Con los controles alineados, la longitud es la del segmento (15)");

        float gruesa = Longitud(t => Cubica(inicio, new Vector2(0, 10), new Vector2(10, 10), new Vector2(10, 0), t), 4);
        float fina = Longitud(t => Cubica(inicio, new Vector2(0, 10), new Vector2(10, 10), new Vector2(10, 0), t), 200);
        Console.WriteLine($"Longitud del arco: {gruesa:F3} con 4 tramos, {fina:F3} con 200");
        MenuEjercicios.Comprobar(fina > gruesa, "Con más tramos la longitud crece (los segmentos rectos acortan las curvas)");
        MenuEjercicios.Comprobar(fina < 10f + 10f + 10f, "La curva nunca es más larga que el polígono de control (30)");
    }
}
