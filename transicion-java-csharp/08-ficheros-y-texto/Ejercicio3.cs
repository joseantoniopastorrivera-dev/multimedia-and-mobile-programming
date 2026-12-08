// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 3. Leer una tabla de enemigos en CSV.
// Enunciado: los diseñadores guardan los datos de los enemigos en una hoja de cálculo exportada a CSV:
//     nombre;vida;velocidad;volador
// Lee el texto línea a línea y crea un record Enemigo por fila, con estas reglas:
//  - la primera línea es la cabecera y se salta;
//  - la velocidad lleva decimales con punto (3.5): se lee con CultureInfo.InvariantCulture;
//  - las filas con errores (campos que faltan, números mal escritos, vida negativa) no se cargan,
//    pero se guarda un mensaje con el número de línea para avisar al diseñador.
// Después, con LINQ, calcula la vida media y el enemigo volador más rápido.
// Usamos ; como separador porque Excel en español lo usa al exportar (la coma es el separador decimal).

using System.Globalization;

class Ejercicio3
{
    public const string Titulo = "CSV: tabla de enemigos con validación";

    record Enemigo(string Nombre, int Vida, double Velocidad, bool Volador);

    static (List<Enemigo> Enemigos, List<string> Errores) LeerCsv(string texto)
    {
        var enemigos = new List<Enemigo>();
        var errores = new List<string>();
        // ReplaceLineEndings deja todos los saltos de línea como "\n", vengan de Windows (\r\n) o de Linux
        string[] lineas = texto.ReplaceLineEndings("\n").Split('\n');

        for (int i = 1; i < lineas.Length; i++)        // i = 1: saltamos la cabecera
        {
            string linea = lineas[i].Trim();
            if (linea.Length == 0)
            {
                continue;
            }
            string[] campos = linea.Split(';');
            int numero = i + 1;                         // Las personas cuentan las líneas desde 1

            if (campos.Length != 4)
            {
                errores.Add($"línea {numero}: se esperaban 4 campos y hay {campos.Length}");
                continue;
            }
            if (!int.TryParse(campos[1], out int vida) || vida < 0)
            {
                errores.Add($"línea {numero}: vida no válida «{campos[1]}»");
                continue;
            }
            // NumberStyles.Float acepta signo y decimales; InvariantCulture fija el punto decimal
            if (!double.TryParse(campos[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double velocidad))
            {
                errores.Add($"línea {numero}: velocidad no válida «{campos[2]}»");
                continue;
            }
            // bool.TryParse acepta "true" y "false" sin importar las mayúsculas
            if (!bool.TryParse(campos[3], out bool volador))
            {
                errores.Add($"línea {numero}: volador debe ser true o false");
                continue;
            }
            enemigos.Add(new Enemigo(campos[0].Trim(), vida, velocidad, volador));
        }
        return (enemigos, errores);
    }

    public static void Ejecutar()
    {
        // Cadena literal sin procesar (""" ... """): permite varias líneas y comillas sin escapar
        string csv = """
            nombre;vida;velocidad;volador
            Slime;20;1.5;false
            Murciélago;8;4.25;true
            Orco;45;2;false
            Fantasma;-5;3;true
            Dragón;300;3.75;TRUE
            Esqueleto;30;2,5;false
            Gólem;120
            Arpía;25;4.5;quizá
            """;

        var (enemigos, errores) = LeerCsv(csv);
        foreach (var e in enemigos)
        {
            // ToString de un record muestra todas sus propiedades
            Console.WriteLine("  " + e);
        }
        foreach (string error in errores)
        {
            Console.WriteLine("  ERROR en " + error);
        }

        MenuEjercicios.Comprobar(enemigos.Count == 4, "Se cargan las 4 filas correctas");
        MenuEjercicios.Comprobar(errores.Count == 4, "Se informan las 4 filas con errores");
        MenuEjercicios.Comprobar(errores[0].StartsWith("línea 5:"), "El primer error (vida negativa) está en la línea 5");
        MenuEjercicios.Comprobar(errores.Any(e => e.Contains("«2,5»")), "Una velocidad con coma decimal se rechaza: el formato es con punto");
        MenuEjercicios.Comprobar(enemigos.Single(e => e.Nombre == "Murciélago").Velocidad == 4.25, "4.25 se lee como 4,25 sea cual sea el idioma del sistema");

        double vidaMedia = enemigos.Average(e => e.Vida);
        Enemigo? masRapido = enemigos.Where(e => e.Volador).MaxBy(e => e.Velocidad);
        Console.WriteLine($"Vida media: {vidaMedia.ToString("F2", CultureInfo.InvariantCulture)}; volador más rápido: {masRapido?.Nombre}");
        MenuEjercicios.Comprobar(vidaMedia == 93.25, "La vida media es (20 + 8 + 45 + 300) / 4 = 93.25");
        MenuEjercicios.Comprobar(masRapido?.Nombre == "Murciélago", "El volador más rápido es el murciélago");
    }
}
