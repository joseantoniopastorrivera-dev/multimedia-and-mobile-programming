// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 7. Funciones de easing y una animación (tween).
// Enunciado: las animaciones de interfaz casi nunca son lineales. Escribe estas curvas de t en [0, 1]:
//  - EaseInQuad (t²): empieza lenta; EaseOutQuad (1 - (1-t)²): acaba lenta;
//  - EaseInOutCubic: lenta al principio y al final;
//  - EaseOutBack: se pasa un poco del destino y vuelve (efecto de rebote suave).
// Después crea un Tween que mueve un valor de A a B en una duración dada con una de esas curvas
// (recibida como Func<float, float>) y avanza con Avanzar(dt), como si lo llamara Update().

class Ejercicio7
{
    public const string Titulo = "Easing: curvas de animación y un tween";

    static float Lineal(float t) => t;
    static float EaseInQuad(float t) => t * t;
    static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);
    static float EaseInOutCubic(float t) => t < 0.5f ? 4f * t * t * t : 1f - MathF.Pow(-2f * t + 2f, 3f) / 2f;

    static float EaseOutBack(float t)
    {
        const float C1 = 1.70158f;      // Constante habitual: cuánto se pasa del destino
        const float C3 = C1 + 1f;
        return 1f + C3 * MathF.Pow(t - 1f, 3f) + C1 * MathF.Pow(t - 1f, 2f);
    }

    class Tween
    {
        readonly float desde, hasta, duracion;
        readonly Func<float, float> curva;
        float transcurrido;

        public Tween(float desde, float hasta, float duracion, Func<float, float> curva)
        {
            this.desde = desde;
            this.hasta = hasta;
            this.duracion = duracion;
            this.curva = curva;
        }

        public bool Terminado => transcurrido >= duracion;

        // Devuelve el valor animado tras avanzar dt segundos
        public float Avanzar(float dt)
        {
            transcurrido = MathF.Min(transcurrido + dt, duracion);
            float t = transcurrido / duracion;
            return desde + (hasta - desde) * curva(t);
        }
    }

    static bool Aprox(float a, float b) => MathF.Abs(a - b) < 0.001f;

    public static void Ejecutar()
    {
        // Diccionario de nombre -> función: las funciones también son datos
        var curvas = new Dictionary<string, Func<float, float>>
        {
            ["Lineal"] = Lineal,
            ["EaseInQuad"] = EaseInQuad,
            ["EaseOutQuad"] = EaseOutQuad,
            ["EaseInOutCubic"] = EaseInOutCubic,
            ["EaseOutBack"] = EaseOutBack,
        };

        foreach (var (nombre, curva) in curvas)
        {
            // Dibujamos cada curva como una barra de 20 caracteres en t = 0.5
            int largo = (int)MathF.Round(curva(0.5f) * 20f);
            Console.WriteLine($"  {nombre,-15} f(0.5) = {curva(0.5f):F3} {new string('=', largo)}");
        }

        MenuEjercicios.Comprobar(curvas.Values.All(f => Aprox(f(0f), 0f) && Aprox(f(1f), 1f)), "Todas las curvas empiezan en 0 y acaban en 1");
        MenuEjercicios.Comprobar(EaseInQuad(0.5f) < 0.5f && EaseOutQuad(0.5f) > 0.5f, "EaseIn va por detrás de la lineal y EaseOut por delante");
        MenuEjercicios.Comprobar(Aprox(EaseInOutCubic(0.5f), 0.5f) && EaseInOutCubic(0.2f) < 0.2f && EaseInOutCubic(0.8f) > 0.8f, "EaseInOutCubic es simétrica: lenta al principio y al final");

        float maximo = Enumerable.Range(0, 101).Max(i => EaseOutBack(i / 100f));
        MenuEjercicios.Comprobar(maximo > 1.05f, "EaseOutBack se pasa del destino antes de volver");

        bool creciente = Enumerable.Range(0, 100).All(i => EaseInOutCubic((i + 1) / 100f) >= EaseInOutCubic(i / 100f));
        MenuEjercicios.Comprobar(creciente, "EaseInOutCubic nunca retrocede");

        // Un panel entra desde x = -300 hasta x = 0 en 0.5 s, a 60 FPS
        var tween = new Tween(-300f, 0f, 0.5f, EaseOutQuad);
        var posiciones = new List<float>();
        while (!tween.Terminado)
        {
            posiciones.Add(tween.Avanzar(1f / 60f));
        }
        Console.WriteLine($"Panel: {posiciones.Count} fotogramas, primer paso {posiciones[0] + 300f:F1} px, último {posiciones[^1] - posiciones[^2]:F2} px");
        MenuEjercicios.Comprobar(Aprox(posiciones[^1], 0f), "El tween acaba exactamente en el destino");
        MenuEjercicios.Comprobar(posiciones.Count == 30, "0.5 s a 60 FPS son 30 fotogramas");
        MenuEjercicios.Comprobar(posiciones[0] + 300f > posiciones[^1] - posiciones[^2], "Con EaseOut el primer paso es más largo que el último");
    }
}
