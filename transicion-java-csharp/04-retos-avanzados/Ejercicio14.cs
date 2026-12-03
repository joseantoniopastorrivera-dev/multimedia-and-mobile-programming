// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 14. Sobrecarga de operadores.
// Enunciado: crea un struct Vector2 inmutable, como el de Unity, con:
//  - los operadores + y - entre vectores, el - unario, * y / por un número (en los dos órdenes);
//  - == y != (siempre van en pareja), junto con Equals y GetHashCode;
//  - las propiedades Magnitud y Normalizado y el método estático Producto (producto escalar);
//  - una conversión implícita desde una tupla (float, float);
//  - ToString con punto decimal, sea cual sea el idioma del sistema.
// En Java no se pueden sobrecargar operadores: habría que escribir a.sumar(b).multiplicar(2).

using System.Globalization;

class Ejercicio14
{
    public const string Titulo = "Sobrecarga de operadores: un Vector2 como el de Unity";

    readonly struct Vector2 : IEquatable<Vector2>
    {
        public float X { get; }
        public float Y { get; }

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static Vector2 Cero => new(0, 0);
        public static Vector2 Arriba => new(0, 1);

        // Un operador es un método estático con la palabra operator
        public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
        public static Vector2 operator -(Vector2 v) => new(-v.X, -v.Y);
        public static Vector2 operator *(Vector2 v, float k) => new(v.X * k, v.Y * k);
        public static Vector2 operator *(float k, Vector2 v) => v * k;   // Para poder escribir 2 * v
        public static Vector2 operator /(Vector2 v, float k) => new(v.X / k, v.Y / k);

        // Si se define ==, el compilador obliga a definir !=
        public static bool operator ==(Vector2 a, Vector2 b) => a.Equals(b);
        public static bool operator !=(Vector2 a, Vector2 b) => !a.Equals(b);

        public bool Equals(Vector2 otro) => X == otro.X && Y == otro.Y;
        public override bool Equals(object? obj) => obj is Vector2 otro && Equals(otro);
        // Objetos iguales deben dar el mismo hash (si no, fallan Dictionary y HashSet)
        public override int GetHashCode() => HashCode.Combine(X, Y);

        public float Magnitud => MathF.Sqrt(X * X + Y * Y);
        public Vector2 Normalizado => Magnitud == 0 ? Cero : this / Magnitud;

        public static float Producto(Vector2 a, Vector2 b) => a.X * b.X + a.Y * b.Y;

        // implicit: la conversión se hace sola, sin cast
        public static implicit operator Vector2((float X, float Y) tupla) => new(tupla.X, tupla.Y);

        public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"({X}, {Y})");
    }

    public static void Ejecutar()
    {
        Vector2 a = (1f, 2f);           // Conversión implícita desde la tupla
        var b = new Vector2(3, 4);
        Console.WriteLine($"a = {a}, b = {b}, a + b = {a + b}, 2 * a = {2 * a}, b normalizado = {b.Normalizado}");

        MenuEjercicios.Comprobar(a + b == new Vector2(4, 6) && b - a == new Vector2(2, 2), "Suma y resta de vectores");
        MenuEjercicios.Comprobar(2 * a == a * 2 && -a == new Vector2(-1, -2), "Multiplicar en los dos órdenes y el menos unario");
        MenuEjercicios.Comprobar(b.Magnitud == 5 && MathF.Abs(b.Normalizado.Magnitud - 1) < 1e-6f, "Magnitud de (3, 4) es 5 y el normalizado mide 1");
        MenuEjercicios.Comprobar(Vector2.Producto((1f, 0f), Vector2.Arriba) == 0, "Dos vectores perpendiculares tienen producto escalar 0");

        // += funciona solo: se traduce a posicion = posicion + Arriba
        Vector2 posicion = Vector2.Cero;
        for (int i = 0; i < 3; i++)
        {
            posicion += Vector2.Arriba;
        }
        MenuEjercicios.Comprobar(posicion == new Vector2(0, 3), "+= usa el operador + definido");

        var visitados = new HashSet<Vector2> { new(1, 1), new(1, 1), new(2, 1) };
        MenuEjercicios.Comprobar(visitados.Count == 2, "HashSet usa Equals y GetHashCode: los vectores iguales cuentan una vez");
        MenuEjercicios.Comprobar(new Vector2(0.5f, -1.5f).ToString() == "(0.5, -1.5)", "ToString con punto decimal en cualquier idioma");
    }
}
