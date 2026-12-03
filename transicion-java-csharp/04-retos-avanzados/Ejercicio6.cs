// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 6. Expresiones switch y patrones.
// Enunciado:
//  - calcula el área de un círculo, un rectángulo o un triángulo con una expresión switch por tipo;
//  - describe una figura usando patrones de propiedad ({ Radio: <= 0 }) y una guarda when para
//    distinguir el cuadrado;
//  - calcula el precio de una entrada con un switch sobre una tupla (edad, estudiante) y patrones
//    relacionales (< 4, >= 65) combinados con or;
//  - di qué es un object cualquiera: null, entero negativo, cadena vacía, array...
// El switch de Java 21 tiene patrones parecidos; el de Java 8 solo compara constantes.

class Ejercicio6
{
    public const string Titulo = "switch con patrones: figuras, tarifas y tipos";

    abstract record Figura;
    record Circulo(double Radio) : Figura;
    record Rectangulo(double Ancho, double Alto) : Figura;
    record Triangulo(double Base, double Altura) : Figura;

    // Una expresión switch devuelve un valor; cada rama es "patrón => resultado"
    static double Area(Figura figura) => figura switch
    {
        Circulo c => Math.PI * c.Radio * c.Radio,
        // Patrón de propiedades: saca Ancho y Alto a variables
        Rectangulo { Ancho: var ancho, Alto: var alto } => ancho * alto,
        Triangulo t => t.Base * t.Altura / 2,
        _ => throw new ArgumentException("Figura desconocida"),   // _ es el default
    };

    static string Describir(Figura figura) => figura switch
    {
        Circulo { Radio: <= 0 } => "Círculo no válido",
        // when añade una condición que el patrón solo no puede expresar
        Rectangulo r when r.Ancho == r.Alto => "Cuadrado",
        Rectangulo => "Rectángulo",
        Circulo => "Círculo",
        Triangulo => "Triángulo",
        _ => "Desconocida",
    };

    // Switch sobre una tupla: se comparan los dos valores a la vez. El orden de las ramas importa
    static string Tarifa(int edad, bool estudiante) => (edad, estudiante) switch
    {
        (< 0, _) => throw new ArgumentOutOfRangeException(nameof(edad)),
        (< 4, _) => "Gratis",
        (< 18, _) or (_, true) => "Reducida",
        (>= 65, _) => "Senior",
        _ => "General",
    };

    static string QueEs(object? valor) => valor switch
    {
        null => "nulo",
        int n when n < 0 => "entero negativo",
        int => "entero",
        string { Length: 0 } => "cadena vacía",
        string s => $"cadena de {s.Length} letras",
        double[] { Length: > 0 } numeros => $"array de {numeros.Length} doubles",
        _ => valor.GetType().Name,
    };

    public static void Ejecutar()
    {
        Figura[] figuras = { new Circulo(1), new Rectangulo(2, 3), new Rectangulo(2, 2), new Triangulo(4, 5), new Circulo(0) };
        foreach (Figura f in figuras)
        {
            Console.WriteLine($"{f} -> {Describir(f)}, área {Area(f):F2}");
        }
        MenuEjercicios.Comprobar(Area(new Rectangulo(2, 3)) == 6 && Area(new Triangulo(4, 5)) == 10, "Áreas del rectángulo y del triángulo");
        MenuEjercicios.Comprobar(Math.Abs(Area(new Circulo(1)) - Math.PI) < 1e-12, "El área del círculo de radio 1 es pi");
        MenuEjercicios.Comprobar(Describir(new Rectangulo(2, 2)) == "Cuadrado" && Describir(new Circulo(0)) == "Círculo no válido", "La guarda when y el patrón de propiedad");

        MenuEjercicios.Comprobar(Tarifa(3, false) == "Gratis", "Menos de 4 años: gratis");
        MenuEjercicios.Comprobar(Tarifa(15, false) == "Reducida" && Tarifa(30, true) == "Reducida", "Menores o estudiantes: reducida");
        MenuEjercicios.Comprobar(Tarifa(70, false) == "Senior" && Tarifa(40, false) == "General", "Senior y general");

        MenuEjercicios.Comprobar(QueEs(null) == "nulo" && QueEs(-3) == "entero negativo" && QueEs("") == "cadena vacía", "Patrones de tipo con null y when");
        MenuEjercicios.Comprobar(QueEs(new[] { 1.0, 2.0 }) == "array de 2 doubles" && QueEs(3.5m) == "Decimal", "Patrón de array y rama por defecto");
    }
}
