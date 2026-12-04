// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 7. Métodos de extensión.
// Enunciado: añade métodos a tipos que no son tuyos, sin heredar de ellos:
//  - string.EsPalindromo(), que ignora espacios, signos y mayúsculas;
//  - string.Capitalizar(), que pone en mayúscula la primera letra de cada palabra;
//  - int.Entre(min, max);
//  - IEnumerable<int>.Mediana(), que lanza una excepción si no hay datos;
//  - IList<T>.Aleatorio(random), genérico para cualquier lista.
// En Java no existen: habría que escribir StringUtils.esPalindromo(texto). LINQ entero está hecho
// con métodos de extensión sobre IEnumerable<T>.

// Los métodos de extensión van en una clase estática, no anidada y no genérica
static class Ejercicio7
{
    public const string Titulo = "Métodos de extensión: string, int y colecciones";

    // "this string texto" convierte el método en uno que se llama como "hola".EsPalindromo()
    public static bool EsPalindromo(this string texto)
    {
        char[] letras = texto.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray();
        // AsEnumerable para usar el Reverse de LINQ, que devuelve una secuencia nueva
        return letras.SequenceEqual(letras.AsEnumerable().Reverse());
    }

    public static string Capitalizar(this string texto)
    {
        string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        // texto[0..1] y texto[1..] son rangos: la primera letra y el resto
        return string.Join(' ', palabras.Select(p => p[..1].ToUpper() + p[1..].ToLower()));
    }

    public static bool Entre(this int n, int min, int max) => n >= min && n <= max;

    public static double Mediana(this IEnumerable<int> numeros)
    {
        List<int> ordenados = numeros.Order().ToList();
        if (ordenados.Count == 0)
        {
            throw new InvalidOperationException("No hay datos");
        }
        int mitad = ordenados.Count / 2;
        // Sumamos como long: dos int grandes sumados se desbordarían y darían un número negativo
        return ordenados.Count % 2 == 1 ? ordenados[mitad] : ((long)ordenados[mitad - 1] + ordenados[mitad]) / 2.0;
    }

    // Genérico: funciona con listas de cualquier tipo
    public static T Aleatorio<T>(this IList<T> lista, Random random) => lista[random.Next(lista.Count)];

    public static void Ejecutar()
    {
        Console.WriteLine($"\"Anita lava la tina\" es palíndromo: {"Anita lava la tina".EsPalindromo()}");
        MenuEjercicios.Comprobar("Anita lava la tina".EsPalindromo() && !"Hola mundo".EsPalindromo(), "EsPalindromo ignora espacios y mayúsculas");
        MenuEjercicios.Comprobar("  hola   MUNDO de c# ".Capitalizar() == "Hola Mundo De C#", "Capitalizar pone mayúscula a cada palabra");
        MenuEjercicios.Comprobar(5.Entre(1, 10) && !11.Entre(1, 10), "Un literal entero también tiene el método Entre");
        MenuEjercicios.Comprobar(new[] { int.MaxValue, int.MaxValue }.Mediana() == int.MaxValue, "La mediana de dos int.MaxValue no se desborda");
        MenuEjercicios.Comprobar(new[] { 7, 1, 3 }.Mediana() == 3 && new List<int> { 4, 1, 3, 2 }.Mediana() == 2.5, "Mediana con número impar y par de datos");

        bool lanzo = false;
        try
        {
            Array.Empty<int>().Mediana();
        }
        catch (InvalidOperationException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Mediana de una colección vacía lanza excepción");

        // Con la misma semilla, Random da siempre la misma secuencia
        var colores = new List<string> { "rojo", "verde", "azul" };
        string elegido = colores.Aleatorio(new Random(7));
        MenuEjercicios.Comprobar(colores.Contains(elegido) && elegido == colores.Aleatorio(new Random(7)), "Aleatorio devuelve un elemento de la lista y es repetible con semilla");

        // Por dentro no hay magia: la llamada equivale a un método estático normal
        MenuEjercicios.Comprobar(Mediana(new[] { 1, 2, 3 }) == 2, "También se puede llamar como método estático");
    }
}
