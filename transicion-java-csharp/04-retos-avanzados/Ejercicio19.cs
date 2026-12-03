// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 19. Records e inmutabilidad.
// Enunciado: define un personaje como record posicional y compáralo con una clase normal:
//  - igualdad por valor (dos records con los mismos datos son iguales) frente a igualdad por referencia;
//  - copias modificadas con with, que dejan el original intacto (SubirNivel devuelve un personaje nuevo);
//  - ToString automático, deconstrucción y uso en un HashSet;
//  - un record Mago que hereda de Personaje y no es igual a un Personaje con los mismos datos base;
//  - un record struct para coordenadas.
// Un record equivale a un record de Java 16, pero en C# además existe with y la herencia entre records.

class Ejercicio19
{
    public const string Titulo = "Records: igualdad por valor, with y deconstrucción";

    // Una línea crea propiedades init, constructor, Equals, GetHashCode, ToString y Deconstruct
    record Personaje(string Nombre, int Nivel, int Vida)
    {
        // Se pueden añadir miembros como en una clase
        public bool Vivo => Vida > 0;

        public Personaje SubirNivel() => this with { Nivel = Nivel + 1, Vida = Vida + 10 };
    }

    record Mago(string Nombre, int Nivel, int Vida, int Mana) : Personaje(Nombre, Nivel, Vida);

    class PersonajeClase
    {
        public string Nombre { get; init; } = "";
        public int Nivel { get; init; }
    }

    readonly record struct Coordenada(int X, int Y);

    public static void Ejecutar()
    {
        var ana = new Personaje("Ana", 1, 100);
        var otraAna = new Personaje("Ana", 1, 100);
        Console.WriteLine(ana);

        MenuEjercicios.Comprobar(ana == otraAna && !ReferenceEquals(ana, otraAna), "Dos records con los mismos datos son iguales aunque sean objetos distintos");
        MenuEjercicios.Comprobar(new PersonajeClase { Nombre = "Ana" } != new PersonajeClase { Nombre = "Ana" }, "Dos objetos de una clase normal con los mismos datos no son iguales");

        Personaje anaNivel2 = ana.SubirNivel();
        MenuEjercicios.Comprobar(ana.Nivel == 1 && anaNivel2.Nivel == 2 && anaNivel2.Vida == 110, "with crea una copia modificada y no toca el original");

        MenuEjercicios.Comprobar(ana.ToString() == "Personaje { Nombre = Ana, Nivel = 1, Vida = 100, Vivo = True }", "ToString automático con todas las propiedades");

        var (nombre, nivel, _) = anaNivel2;   // Deconstrucción en variables
        MenuEjercicios.Comprobar(nombre == "Ana" && nivel == 2, "Deconstrucción de un record posicional");

        var grupo = new HashSet<Personaje> { ana, otraAna, anaNivel2 };
        MenuEjercicios.Comprobar(grupo.Count == 2, "En un HashSet los records iguales cuentan una vez");

        Personaje merlin = new Mago("Merlín", 5, 80, 200);
        MenuEjercicios.Comprobar(merlin != new Personaje("Merlín", 5, 80), "Un Mago no es igual a un Personaje con los mismos datos: el tipo también cuenta");
        MenuEjercicios.Comprobar(merlin.SubirNivel() is Mago { Mana: 200, Nivel: 6 }, "with sobre un Mago conserva el tipo Mago y su maná");

        var a = new Coordenada(2, 3);
        var b = a with { Y = 4 };
        MenuEjercicios.Comprobar(a.Y == 3 && b == new Coordenada(2, 4), "record struct: igualdad por valor y with también");

        // Esta línea no compila, porque las propiedades de un record posicional son init:
        // ana.Vida = 0;
    }
}
