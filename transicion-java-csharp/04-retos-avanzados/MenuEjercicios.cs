// Autor: JAPR
// Fecha: 03/12/2026
// Menú del proyecto 04: retos avanzados de la transición de Java a C#.
// Cada ejercicio es una clase EjercicioN con una constante Titulo y un método Ejecutar().
// El menú las encuentra solo con reflexión, así que añadir un ejercicio no obliga a tocar este fichero.
// Cada ejercicio se comprueba a sí mismo con Comprobar(), que pinta ✔ o ✘.
// Uso:  dotnet run            -> menú interactivo
//       dotnet run -- 5       -> ejecuta solo el ejercicio 5
//       dotnet run -- todos   -> ejecuta todos y devuelve 1 si alguna comprobación falla
//       (con un ejercicio que no existe muestra un error y devuelve 2)

using System.Reflection;

class MenuEjercicios
{
    // Colores (los mismos que en los proyectos 01 y 02)
    public const string Verde = "\x1b[38;2;80;200;120m";
    public const string Rojo = "\x1b[38;2;192;57;43m";
    public const string Azul = "\x1b[38;2;52;152;219m";
    public const string Reset = "\x1b[0m";

    // Número de comprobaciones fallidas en toda la ejecución
    static int fallos = 0;

    // Comprobación que usan todos los ejercicios: si la condición es falsa, cuenta un fallo
    public static void Comprobar(bool condicion, string descripcion)
    {
        if (condicion)
        {
            Console.WriteLine($"{Verde}  ✔ {descripcion}{Reset}");
        }
        else
        {
            fallos++;
            Console.WriteLine($"{Rojo}  ✘ {descripcion}{Reset}");
        }
    }

    // Busca en el propio programa las clases llamadas EjercicioN.
    // Devuelve una lista de tuplas con nombre: (número, título, método a ejecutar)
    static List<(int Numero, string Titulo, Action Ejecutar)> BuscarEjercicios()
    {
        var lista = new List<(int Numero, string Titulo, Action Ejecutar)>();

        foreach (Type tipo in Assembly.GetExecutingAssembly().GetTypes())
        {
            // "Ejercicio12"[9..] es "12": el operador de rango .. corta la cadena
            if (!tipo.Name.StartsWith("Ejercicio") || !int.TryParse(tipo.Name["Ejercicio".Length..], out int numero))
            {
                continue;
            }

            MethodInfo? metodo = tipo.GetMethod("Ejecutar", BindingFlags.Public | BindingFlags.Static);
            if (metodo == null)
            {
                continue;
            }

            // Una constante es un campo estático: se lee con GetValue(null)
            string titulo = tipo.GetField("Titulo")?.GetValue(null) as string ?? "(sin título)";
            lista.Add((numero, titulo, () => metodo.Invoke(null, null)));
        }

        // Ordenamos por número con una lambda que compara dos tuplas
        lista.Sort((a, b) => a.Numero.CompareTo(b.Numero));
        return lista;
    }

    // Ejecuta un ejercicio con su cabecera
    static void Lanzar((int Numero, string Titulo, Action Ejecutar) ejercicio)
    {
        Console.WriteLine($"\n{Azul}--- Ejercicio {ejercicio.Numero}: {ejercicio.Titulo} ---{Reset}");
        ejercicio.Ejecutar();
    }

    // Main devuelve int: es el código de salida del programa (0 = todo bien)
    public static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var ejercicios = BuscarEjercicios();

        // Modo sin menú: útil para probarlo todo de una vez
        if (args.Length > 0)
        {
            var elegidos = ejercicios.FindAll(e => args[0] == "todos" || args[0] == e.Numero.ToString());
            if (elegidos.Count == 0)
            {
                // Sin esto, un número que no existe no ejecutaría nada y saldría "todo correcto"
                Console.WriteLine($"{Rojo}ERROR: no existe el ejercicio \"{args[0]}\". Usa un número de la lista o \"todos\".{Reset}");
                return 2;
            }
            foreach (var ejercicio in elegidos)
            {
                Lanzar(ejercicio);
            }
            Console.WriteLine(fallos == 0 ? $"\n{Verde}Todas las comprobaciones correctas{Reset}" : $"\n{Rojo}Comprobaciones fallidas: {fallos}{Reset}");
            return fallos == 0 ? 0 : 1;
        }

        int opcion = 0;
        while (opcion != -1)
        {
            Console.WriteLine(Azul + "\n--- RETOS AVANZADOS DE JAVA A C# ---" + Reset);
            if (ejercicios.Count == 0)
            {
                Console.WriteLine("Todavía no hay ejercicios.");
            }
            foreach (var ejercicio in ejercicios)
            {
                Console.WriteLine($"{ejercicio.Numero}. {ejercicio.Titulo}");
            }
            Console.WriteLine(Verde + "-1. Salir." + Reset);

            Console.Write("\nIntroduce una opción: ");
            string? respuesta = Console.ReadLine();
            if (respuesta == null)
            {
                break; // Fin de la entrada (por ejemplo, Ctrl+Z)
            }

            if (!int.TryParse(respuesta, out opcion) || (opcion != -1 && !ejercicios.Exists(e => e.Numero == opcion)))
            {
                Console.WriteLine(Rojo + "ERROR: Introduce una opción de la lista." + Reset);
                opcion = 0;
            }
            else if (opcion != -1)
            {
                Lanzar(ejercicios.Find(e => e.Numero == opcion));
                Console.WriteLine("\nPulse Intro para volver al menú...");
                Console.ReadLine();
            }
        }
        Console.WriteLine(Verde + "Saliendo del programa..." + Reset);
        return 0;
    }
}
