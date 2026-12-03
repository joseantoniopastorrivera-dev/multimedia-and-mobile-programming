// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 2. struct frente a class.
// Enunciado: define un punto como struct (tipo valor) y otro igual como class (tipo referencia) y
// demuestra con comprobaciones:
//  - qué pasa al copiar uno en otra variable y cambiar la copia;
//  - qué pasa al pasarlos a un método que los modifica, y cómo cambia el struct con ref;
//  - cómo empieza un array de cada tipo;
//  - qué compara Equals en cada caso.
// En Java todos los objetos son referencias; en C# los struct (como Vector3 en Unity) se copian enteros.

class Ejercicio2
{
    public const string Titulo = "struct frente a class: copia por valor y por referencia";

    // Tipo valor: la variable contiene los datos
    struct PuntoValor
    {
        public int X;
        public int Y;

        public PuntoValor(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // Tipo referencia: la variable contiene la dirección del objeto
    class PuntoReferencia
    {
        public int X;
        public int Y;

        public PuntoReferencia(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // Recibe una copia del struct: lo que cambie aquí se pierde al salir
    static void MoverValor(PuntoValor p) => p.X += 10;

    // Recibe una copia de la referencia: apunta al mismo objeto, así que el cambio se ve fuera
    static void MoverReferencia(PuntoReferencia p) => p.X += 10;

    // ref pasa la variable original, no una copia
    static void MoverConRef(ref PuntoValor p) => p.X += 10;

    public static void Ejecutar()
    {
        // 1. Copiar en otra variable
        var a = new PuntoValor(1, 2);
        var b = a;          // Copia los dos campos
        b.X = 99;
        Console.WriteLine($"struct: a = {a}, b = {b}");
        MenuEjercicios.Comprobar(a.X == 1, "Cambiar la copia de un struct no cambia el original");

        var c = new PuntoReferencia(1, 2);
        var d = c;          // Copia solo la referencia: c y d son el mismo objeto
        d.X = 99;
        Console.WriteLine($"class:  c = {c}, d = {d}");
        MenuEjercicios.Comprobar(c.X == 99, "Cambiar d cambia c, porque las dos variables apuntan al mismo objeto");

        // 2. Pasar a un método
        MoverValor(a);
        MenuEjercicios.Comprobar(a.X == 1, "Un método que recibe un struct trabaja con una copia");
        MoverReferencia(c);
        MenuEjercicios.Comprobar(c.X == 109, "Un método que recibe una clase modifica el objeto original");
        MoverConRef(ref a);
        MenuEjercicios.Comprobar(a.X == 11, "Con ref el método sí modifica el struct original");

        // 3. Arrays
        var puntosValor = new PuntoValor[3];
        puntosValor[0].X = 5;   // Ya existen: no hay que hacer new de cada elemento
        MenuEjercicios.Comprobar(puntosValor[0].X == 5 && puntosValor[1].X == 0, "Un array de structs nace con todos sus elementos a cero");
        var puntosReferencia = new PuntoReferencia?[3];
        MenuEjercicios.Comprobar(puntosReferencia[0] == null, "Un array de clases nace lleno de null, como en Java");

        // 4. Igualdad
        MenuEjercicios.Comprobar(new PuntoValor(1, 2).Equals(new PuntoValor(1, 2)), "Equals de un struct compara campo a campo");
        MenuEjercicios.Comprobar(!new PuntoReferencia(1, 2).Equals(new PuntoReferencia(1, 2)), "Equals de una clase sin redefinir compara referencias");
    }
}
