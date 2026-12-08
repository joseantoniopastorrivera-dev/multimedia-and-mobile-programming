// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 4. Sobrecarga, parámetros opcionales, argumentos con nombre y params.
// Enunciado: escribe los métodos que crean efectos de sonido en un juego:
//  - Reproducir(nombre, volumen = 1.0, repetir = false): con parámetros opcionales (valor por defecto);
//  - llamadas con argumentos con nombre, para saltarse uno: Reproducir("lluvia", repetir: true);
//  - Mezclar(params string[] sonidos): admite cualquier número de argumentos sueltos;
//  - Dano(int), Dano(int, bool critico) y Dano(double): sobrecargas, el compilador elige por los tipos.
// Java no tiene parámetros opcionales ni con nombre: hay que escribir una sobrecarga por cada combinación.
// Los ... de Java (varargs) equivalen a params en C#.

using System.Globalization;

class Ejercicio4
{
    public const string Titulo = "Sobrecarga, parámetros opcionales, con nombre y params";

    // Los valores por defecto tienen que ser constantes conocidas al compilar
    static string Reproducir(string nombre, double volumen = 1.0, bool repetir = false)
    {
        // Formateamos el volumen con InvariantCulture para que salga 0.5 y no 0,5
        string vol = volumen.ToString("0.0", CultureInfo.InvariantCulture);
        return $"{nombre} vol={vol}{(repetir ? " en bucle" : "")}";
    }

    // params: dentro del método "sonidos" es un array normal
    static string Mezclar(params string[] sonidos) =>
        sonidos.Length == 0 ? "silencio" : string.Join(" + ", sonidos);

    // Tres sobrecargas: mismo nombre, distintos parámetros
    static string Dano(int cantidad) => $"int {cantidad}";
    static string Dano(int cantidad, bool critico) => critico ? $"crítico {cantidad * 2}" : Dano(cantidad);
    static string Dano(double cantidad) => $"double {Math.Round(cantidad, MidpointRounding.AwayFromZero)}";

    public static void Ejecutar()
    {
        string[] llamadas =
        {
            Reproducir("salto"),
            Reproducir("explosión", 0.5),
            Reproducir("lluvia", repetir: true),                     // Nos saltamos volumen con un argumento con nombre
            Reproducir(volumen: 0.2, nombre: "viento", repetir: true), // Con nombre, el orden da igual
        };
        foreach (string l in llamadas)
        {
            Console.WriteLine("  " + l);
        }
        MenuEjercicios.Comprobar(llamadas[0] == "salto vol=1.0", "Sin argumentos opcionales se usan los valores por defecto");
        MenuEjercicios.Comprobar(llamadas[1] == "explosión vol=0.5", "Se puede dar solo el primer opcional");
        MenuEjercicios.Comprobar(llamadas[2] == "lluvia vol=1.0 en bucle", "Con argumentos con nombre se salta un opcional");
        MenuEjercicios.Comprobar(llamadas[3] == "viento vol=0.2 en bucle", "Con nombre, los argumentos van en cualquier orden");

        MenuEjercicios.Comprobar(Mezclar() == "silencio", "params sin argumentos recibe un array vacío");
        MenuEjercicios.Comprobar(Mezclar("pasos", "lluvia", "trueno") == "pasos + lluvia + trueno", "params con tres argumentos sueltos");
        MenuEjercicios.Comprobar(Mezclar(new[] { "a", "b" }) == "a + b", "params también acepta un array ya hecho");

        Console.WriteLine($"  Dano(7) -> {Dano(7)}; Dano(7, true) -> {Dano(7, true)}; Dano(7.5) -> {Dano(7.5)}");
        MenuEjercicios.Comprobar(Dano(7) == "int 7", "Con un int se elige la sobrecarga de int");
        MenuEjercicios.Comprobar(Dano(7, critico: true) == "crítico 14", "Con int y bool se elige la de dos parámetros");
        MenuEjercicios.Comprobar(Dano(7.5) == "double 8", "Con un double se elige la de double (y redondea 7.5 a 8)");
        MenuEjercicios.Comprobar(Dano(7.5f) == "double 8", "Un float no tiene sobrecarga propia: se convierte a double");
        // Un long no se puede convertir a int sin perder datos, pero sí a double: elige la de double
        MenuEjercicios.Comprobar(Dano(7L) == "double 7", "Un long usa la sobrecarga de double, no la de int");
    }
}
