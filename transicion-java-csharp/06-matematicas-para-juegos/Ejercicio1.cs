// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 1. Interpolación: Lerp, InverseLerp, Clamp y Remap.
// Enunciado: escribe las funciones que Unity tiene en Mathf y úsalas en un juego:
//  - Clamp01(t): limita t al intervalo [0, 1];
//  - Lerp(a, b, t): el valor que está al t por uno del camino de a a b (t se limita a [0, 1]);
//  - InverseLerp(a, b, v): lo contrario, qué t da el valor v;
//  - Remap(v, deA, deB, aA, aB): pasa v de un rango a otro (por ejemplo, la vida a un ancho de barra);
//  - SmoothStep(a, b, t): como Lerp, pero arranca y frena suave (curva 3t² - 2t³).
// Usa float, como Unity. Los float tienen errores de redondeo: compara con un margen (Aprox).

class Ejercicio1
{
    public const string Titulo = "Lerp, InverseLerp, Clamp, Remap y SmoothStep";

    static float Clamp01(float t) => Math.Clamp(t, 0f, 1f);

    static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);

    static float InverseLerp(float a, float b, float v)
    {
        // Si a == b no hay rango: cualquier t serviría, devolvemos 0 en vez de dividir entre 0
        return a == b ? 0f : Clamp01((v - a) / (b - a));
    }

    static float Remap(float v, float deA, float deB, float aA, float aB) => Lerp(aA, aB, InverseLerp(deA, deB, v));

    static float SmoothStep(float a, float b, float t)
    {
        t = Clamp01(t);
        return Lerp(a, b, t * t * (3f - 2f * t));
    }

    // Dos float "son iguales" si se diferencian en menos de una milésima
    static bool Aprox(float x, float y) => MathF.Abs(x - y) < 0.001f;

    public static void Ejecutar()
    {
        // Barra de vida de 200 píxeles para un personaje con 37 de 50 puntos de vida
        float ancho = Remap(37, 0, 50, 0, 200);
        int llenos = (int)MathF.Round(ancho / 10f);
        Console.WriteLine($"Vida 37/50 -> {ancho:F1} px  [{new string('#', llenos)}{new string('-', 20 - llenos)}]");

        MenuEjercicios.Comprobar(Aprox(Lerp(10, 20, 0.25f), 12.5f), "Lerp(10, 20, 0.25) = 12.5");
        MenuEjercicios.Comprobar(Aprox(Lerp(10, 20, 3f), 20f) && Aprox(Lerp(10, 20, -1f), 10f), "Lerp limita t: fuera de [0, 1] se queda en los extremos");
        MenuEjercicios.Comprobar(Aprox(InverseLerp(10, 20, 17.5f), 0.75f), "InverseLerp(10, 20, 17.5) = 0.75");
        MenuEjercicios.Comprobar(Aprox(InverseLerp(5, 5, 5), 0f), "InverseLerp con rango vacío devuelve 0 sin dividir entre 0");
        MenuEjercicios.Comprobar(Aprox(ancho, 148f), "37 de vida sobre 50 son 148 de 200 píxeles");
        MenuEjercicios.Comprobar(Aprox(Remap(0.5f, 0, 1, 100, 0), 50f), "Remap también funciona con rangos al revés");

        // SmoothStep coincide con Lerp en los extremos y en el centro, pero avanza menos al principio
        MenuEjercicios.Comprobar(Aprox(SmoothStep(0, 1, 0.5f), 0.5f) && Aprox(SmoothStep(0, 1, 1f), 1f), "SmoothStep pasa por 0.5 en el centro y acaba en 1");
        MenuEjercicios.Comprobar(SmoothStep(0, 1, 0.1f) < Lerp(0, 1, 0.1f), "SmoothStep arranca más despacio que Lerp");

        // Lerp con t fijo en cada fotograma: el valor se acerca al destino sin llegar nunca del todo
        float camara = 0f;
        for (int frame = 0; frame < 30; frame++)
        {
            camara = Lerp(camara, 100f, 0.2f);
        }
        Console.WriteLine($"Cámara tras 30 frames siguiendo al jugador: {camara:F3}");
        MenuEjercicios.Comprobar(camara > 99.8f && camara < 100f, "Seguir con Lerp(actual, destino, 0.2) se acerca sin pasarse");
    }
}
