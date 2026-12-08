// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 3. Colisiones: rectángulos (AABB) y círculos.
// Enunciado: sin motor de físicas, detecta choques entre formas sencillas:
//  - AABB contra AABB: dos rectángulos alineados con los ejes se tocan si se solapan en X y en Y;
//  - círculo contra círculo: se tocan si la distancia entre centros es menor o igual que la suma de radios;
//  - círculo contra AABB: busca el punto del rectángulo más cercano al centro del círculo (Clamp);
//  - Penetracion(): cuánto hay que mover un AABB para sacarlo del otro por el eje más corto.
// AABB significa Axis-Aligned Bounding Box. Es lo que usa BoxCollider2D cuando no está girado.
// Comparamos distancias al cuadrado para no calcular raíces cuadradas, que son más lentas.

using System.Numerics;

class Ejercicio3
{
    public const string Titulo = "Colisiones AABB, círculo y empuje de salida";

    // Rectángulo dado por su centro y su media anchura/altura, como los colliders de Unity
    readonly record struct Caja(Vector2 Centro, Vector2 MitadTamano)
    {
        public Vector2 Min => Centro - MitadTamano;
        public Vector2 Max => Centro + MitadTamano;
    }

    readonly record struct Circulo(Vector2 Centro, float Radio);

    static bool Choca(Caja a, Caja b) =>
        a.Min.X <= b.Max.X && a.Max.X >= b.Min.X && a.Min.Y <= b.Max.Y && a.Max.Y >= b.Min.Y;

    static bool Choca(Circulo a, Circulo b)
    {
        float sumaRadios = a.Radio + b.Radio;
        return Vector2.DistanceSquared(a.Centro, b.Centro) <= sumaRadios * sumaRadios;
    }

    static bool Choca(Circulo c, Caja caja)
    {
        // Vector2.Clamp limita cada coordenada al rectángulo: es el punto de la caja más cercano al círculo
        Vector2 cercano = Vector2.Clamp(c.Centro, caja.Min, caja.Max);
        return Vector2.DistanceSquared(cercano, c.Centro) <= c.Radio * c.Radio;
    }

    // Vector mínimo que hay que sumar a "a" para que deje de solapar a "b" (cero si no se solapan)
    static Vector2 Penetracion(Caja a, Caja b)
    {
        Vector2 distancia = b.Centro - a.Centro;
        Vector2 solape = a.MitadTamano + b.MitadTamano - Vector2.Abs(distancia);
        if (solape.X <= 0 || solape.Y <= 0)
        {
            return Vector2.Zero;
        }
        // Salimos por el eje en el que el solape es menor, alejándonos de b
        if (solape.X < solape.Y)
        {
            return new Vector2(distancia.X > 0 ? -solape.X : solape.X, 0);
        }
        return new Vector2(0, distancia.Y > 0 ? -solape.Y : solape.Y);
    }

    public static void Ejecutar()
    {
        var jugador = new Caja(new Vector2(0, 0), new Vector2(1, 1));
        var suelo = new Caja(new Vector2(0, -1.5f), new Vector2(5, 0.75f));
        var muro = new Caja(new Vector2(3, 0), new Vector2(0.5f, 3));

        MenuEjercicios.Comprobar(Choca(jugador, suelo), "El jugador toca el suelo (se solapan 0.25 en Y)");
        MenuEjercicios.Comprobar(!Choca(jugador, muro), "El jugador no toca el muro");
        MenuEjercicios.Comprobar(Choca(jugador, new Caja(new Vector2(2, 0), new Vector2(1, 1))), "Dos cajas que solo se tocan por el borde cuentan como choque");

        Vector2 empuje = Penetracion(jugador, suelo);
        Console.WriteLine($"Empuje para sacar al jugador del suelo: {empuje}");
        MenuEjercicios.Comprobar(empuje == new Vector2(0, 0.25f), "Se le empuja 0.25 hacia arriba, por el eje de menor solape");
        MenuEjercicios.Comprobar(!Choca(jugador with { Centro = jugador.Centro + empuje + new Vector2(0, 0.01f) }, suelo), "Tras el empuje (y un pelo más) ya no choca");
        MenuEjercicios.Comprobar(Penetracion(jugador, muro) == Vector2.Zero, "Sin solape, el empuje es cero");

        var bala = new Circulo(new Vector2(4, 4), 0.5f);
        var escudo = new Circulo(new Vector2(5, 5), 1f);
        MenuEjercicios.Comprobar(Choca(bala, escudo), "Bala y escudo chocan (distancia 1.41 <= 1.5)");
        MenuEjercicios.Comprobar(!Choca(bala with { Centro = new Vector2(3, 3) }, escudo), "Más lejos ya no chocan (distancia 2.83)");

        // La esquina del muro está en (2.5, 3). Un círculo cerca de la esquina pero fuera no debe chocar,
        // aunque su caja envolvente sí lo haría
        var esquina = new Circulo(new Vector2(2, 3.5f), 0.6f);
        MenuEjercicios.Comprobar(!Choca(esquina, muro), "Un círculo junto a la esquina no choca (distancia 0.71 > 0.6)");
        MenuEjercicios.Comprobar(Choca(esquina with { Radio = 0.8f }, muro), "Con radio 0.8 sí llega a la esquina");
    }
}
