// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 2. Trigonometría: apuntar, rotar y girar en círculo.
// Enunciado: con System.Numerics.Vector2 (el Vector2 de .NET, muy parecido al de Unity):
//  - AnguloHacia(origen, destino): ángulo en grados para que una torreta apunte al objetivo (Math.Atan2);
//  - Rotar(punto, grados): gira un punto alrededor del origen;
//  - PuntoEnCirculo(centro, radio, grados): posición de un satélite que orbita;
//  - EstaEnCono(...): si un enemigo ve al jugador (dentro de su ángulo de visión y a menos de cierta distancia).
// Las funciones trigonométricas de .NET trabajan en radianes: grados * PI / 180.
// Atan2(y, x) es mejor que Atan(y / x): no divide entre cero y distingue los cuatro cuadrantes.

using System.Numerics;

class Ejercicio2
{
    public const string Titulo = "Trigonometría: apuntar, rotar y orbitar";

    const float GradosARadianes = MathF.PI / 180f;

    static float AnguloHacia(Vector2 origen, Vector2 destino)
    {
        Vector2 d = destino - origen;
        return MathF.Atan2(d.Y, d.X) / GradosARadianes;
    }

    static Vector2 Rotar(Vector2 p, float grados)
    {
        float r = grados * GradosARadianes;
        float cos = MathF.Cos(r), sin = MathF.Sin(r);
        // Matriz de rotación 2D: (x cos - y sin, x sin + y cos)
        return new Vector2(p.X * cos - p.Y * sin, p.X * sin + p.Y * cos);
    }

    static Vector2 PuntoEnCirculo(Vector2 centro, float radio, float grados)
    {
        float r = grados * GradosARadianes;
        return centro + radio * new Vector2(MathF.Cos(r), MathF.Sin(r));
    }

    static bool EstaEnCono(Vector2 enemigo, Vector2 mirandoA, Vector2 jugador, float aperturaGrados, float alcance)
    {
        Vector2 hacia = jugador - enemigo;
        if (hacia.Length() > alcance)
        {
            return false;
        }
        // El producto escalar de dos vectores unitarios es el coseno del ángulo que forman
        float coseno = Vector2.Dot(Vector2.Normalize(mirandoA), Vector2.Normalize(hacia));
        return coseno >= MathF.Cos(aperturaGrados / 2f * GradosARadianes);
    }

    static bool Aprox(float a, float b) => MathF.Abs(a - b) < 0.001f;
    static bool Aprox(Vector2 a, Vector2 b) => Vector2.Distance(a, b) < 0.001f;

    public static void Ejecutar()
    {
        var torreta = new Vector2(2, 2);
        Console.WriteLine($"Ángulo de la torreta hacia (5, 5): {AnguloHacia(torreta, new Vector2(5, 5)):F1}°");

        MenuEjercicios.Comprobar(Aprox(AnguloHacia(torreta, new Vector2(5, 5)), 45f), "Hacia arriba a la derecha son 45°");
        MenuEjercicios.Comprobar(Aprox(AnguloHacia(torreta, new Vector2(-1, 2)), 180f), "Justo a la izquierda son 180°");
        MenuEjercicios.Comprobar(Aprox(AnguloHacia(torreta, new Vector2(2, -3)), -90f), "Justo debajo son -90° (Atan2 distingue el cuadrante)");

        MenuEjercicios.Comprobar(Aprox(Rotar(new Vector2(1, 0), 90), new Vector2(0, 1)), "Girar (1, 0) 90° da (0, 1)");
        MenuEjercicios.Comprobar(Aprox(Rotar(Rotar(new Vector2(3, 4), 30), -30), new Vector2(3, 4)), "Girar 30° y luego -30° deja el punto como estaba");
        MenuEjercicios.Comprobar(Aprox(Rotar(new Vector2(3, 4), 77).Length(), 5f), "Girar no cambia la distancia al origen");

        // Un satélite da una vuelta en 8 pasos de 45°
        var centro = new Vector2(10, 10);
        var orbita = Enumerable.Range(0, 8).Select(i => PuntoEnCirculo(centro, 3, i * 45f)).ToList();
        MenuEjercicios.Comprobar(orbita.All(p => Aprox(Vector2.Distance(p, centro), 3f)), "Todos los puntos de la órbita están a radio 3 del centro");
        MenuEjercicios.Comprobar(Aprox(orbita[2], new Vector2(10, 13)), "A 90° el satélite está justo encima del centro");

        var enemigo = new Vector2(0, 0);
        var mira = new Vector2(1, 0);
        MenuEjercicios.Comprobar(EstaEnCono(enemigo, mira, new Vector2(5, 1), 60, 10), "Ve a un jugador delante y algo desviado");
        MenuEjercicios.Comprobar(!EstaEnCono(enemigo, mira, new Vector2(1, 3), 60, 10), "No ve a un jugador a 71° de su frente con un cono de 60°");
        MenuEjercicios.Comprobar(!EstaEnCono(enemigo, mira, new Vector2(20, 0), 60, 10), "No ve a un jugador fuera de su alcance");
        MenuEjercicios.Comprobar(!EstaEnCono(enemigo, mira, new Vector2(-5, 0), 60, 10), "No ve a un jugador que está a su espalda");
    }
}
