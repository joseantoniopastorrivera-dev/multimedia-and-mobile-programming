// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 4. Física con deltaTime: un salto igual a 30 y a 144 FPS.
// Enunciado: simula el salto de un personaje con gravedad, paso a paso, como haría Update():
//  - cada fotograma: velocidad += gravedad * dt; posición += velocidad * dt (Euler semi-implícito);
//  - Simular(fps) devuelve la altura máxima y el tiempo que pasa en el aire;
//  - compara el resultado con la fórmula exacta: altura = v² / (2g) y tiempo = 2v / g;
//  - demuestra el error clásico: mover "5 unidades por fotograma" en vez de "5 por segundo".
// Multiplicar por Time.deltaTime hace que el juego vaya igual de rápido en cualquier ordenador.
// Con dt más pequeño (más FPS) la simulación se acerca más a la fórmula exacta.

class Ejercicio4
{
    public const string Titulo = "deltaTime: un salto independiente de los FPS";

    const float Gravedad = -20f;        // Unidades por segundo al cuadrado
    const float Impulso = 10f;          // Velocidad vertical al saltar

    static (float AlturaMaxima, float TiempoEnAire) Simular(int fps)
    {
        float dt = 1f / fps;
        float y = 0f, velocidad = Impulso, maxima = 0f, tiempo = 0f;

        // do-while: al menos un paso, porque al empezar y vale 0 y la condición fallaría
        do
        {
            velocidad += Gravedad * dt;     // Primero la velocidad...
            y += velocidad * dt;            // ...y con la velocidad nueva, la posición (semi-implícito)
            maxima = MathF.Max(maxima, y);
            tiempo += dt;
        }
        while (y > 0f);

        return (maxima, tiempo);
    }

    // Movimiento horizontal durante un segundo con y sin deltaTime
    static (float ConDelta, float SinDelta) Correr(int fps)
    {
        float dt = 1f / fps, conDelta = 0f, sinDelta = 0f;
        for (int frame = 0; frame < fps; frame++)
        {
            conDelta += 5f * dt;    // 5 unidades por segundo
            sinDelta += 5f;         // 5 unidades por fotograma: depende de los FPS
        }
        return (conDelta, sinDelta);
    }

    public static void Ejecutar()
    {
        float alturaExacta = Impulso * Impulso / (2f * -Gravedad);     // 2.5
        float tiempoExacto = 2f * Impulso / -Gravedad;                   // 1.0
        Console.WriteLine($"Fórmula exacta: altura {alturaExacta:F3}, tiempo {tiempoExacto:F3} s");

        var resultados = new Dictionary<int, (float AlturaMaxima, float TiempoEnAire)>();
        foreach (int fps in new[] { 30, 60, 144 })
        {
            resultados[fps] = Simular(fps);
            Console.WriteLine($"  {fps,3} FPS: altura {resultados[fps].AlturaMaxima:F3}, tiempo {resultados[fps].TiempoEnAire:F3} s");
        }

        MenuEjercicios.Comprobar(resultados.Values.All(r => MathF.Abs(r.AlturaMaxima - alturaExacta) < 0.2f), "A 30, 60 y 144 FPS la altura se queda a menos de 0.2 de la exacta");
        MenuEjercicios.Comprobar(resultados.Values.All(r => MathF.Abs(r.TiempoEnAire - tiempoExacto) < 0.05f), "El tiempo en el aire se queda a menos de 0.05 s del exacto");
        MenuEjercicios.Comprobar(MathF.Abs(resultados[144].AlturaMaxima - alturaExacta) < MathF.Abs(resultados[30].AlturaMaxima - alturaExacta), "A más FPS, menos error");

        var a30 = Correr(30);
        var a144 = Correr(144);
        Console.WriteLine($"En 1 s, con deltaTime: {a30.ConDelta:F2} (30 FPS) y {a144.ConDelta:F2} (144 FPS)");
        Console.WriteLine($"En 1 s, sin deltaTime: {a30.SinDelta:F0} (30 FPS) y {a144.SinDelta:F0} (144 FPS)");
        MenuEjercicios.Comprobar(MathF.Abs(a30.ConDelta - 5f) < 0.001f && MathF.Abs(a144.ConDelta - 5f) < 0.001f, "Con deltaTime recorre 5 unidades por segundo a cualquier FPS");
        MenuEjercicios.Comprobar(a144.SinDelta / a30.SinDelta > 4.7f, "Sin deltaTime, a 144 FPS corre casi 5 veces más que a 30 FPS");
    }
}
