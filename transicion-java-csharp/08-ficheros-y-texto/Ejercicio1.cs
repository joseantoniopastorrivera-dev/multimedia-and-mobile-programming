// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 1. Guardar y cargar una partida en un fichero de texto.
// Enunciado: guarda la partida en un fichero con una línea "clave=valor" por dato (como un .ini):
//  - Guardar(ruta, datos) escribe todas las líneas con File.WriteAllLines;
//  - Cargar(ruta) las lee con File.ReadAllLines y las convierte en un Dictionary<string, string>;
//  - ignora las líneas vacías y los comentarios (empiezan por #) y no se rompe con un "=" en el valor;
//  - si el fichero no existe, devuelve una partida nueva con valores por defecto.
// Path.Combine junta carpetas con el separador correcto (\ en Windows, / en Linux) y
// Path.GetTempPath() da la carpeta temporal del sistema, donde podemos escribir sin ensuciar el proyecto.

class Ejercicio1
{
    public const string Titulo = "Guardar y cargar una partida en un fichero de texto";

    static readonly Dictionary<string, string> PorDefecto = new() { ["nivel"] = "1", ["vidas"] = "3", ["nombre"] = "Jugador" };

    static void Guardar(string ruta, Dictionary<string, string> datos)
    {
        var lineas = new List<string> { "# Partida guardada" };
        lineas.AddRange(datos.Select(par => $"{par.Key}={par.Value}"));
        File.WriteAllLines(ruta, lineas);
    }

    static Dictionary<string, string> Cargar(string ruta)
    {
        if (!File.Exists(ruta))
        {
            return new Dictionary<string, string>(PorDefecto);     // Copia, para no modificar los valores por defecto
        }

        var datos = new Dictionary<string, string>();
        foreach (string linea in File.ReadAllLines(ruta))
        {
            string limpia = linea.Trim();
            if (limpia.Length == 0 || limpia.StartsWith('#'))
            {
                continue;
            }
            // IndexOf busca solo el primer "=": lo que venga después forma parte del valor
            int igual = limpia.IndexOf('=');
            if (igual <= 0)
            {
                continue;   // Línea sin clave: la descartamos
            }
            datos[limpia[..igual].Trim()] = limpia[(igual + 1)..].Trim();
        }
        return datos;
    }

    public static void Ejecutar()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), "pmdm-08-ej1-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            string ruta = Path.Combine(carpeta, "partida.txt");

            var nueva = Cargar(ruta);
            MenuEjercicios.Comprobar(nueva["nivel"] == "1" && nueva.Count == 3, "Sin fichero, se carga una partida nueva");

            nueva["nivel"] = "4";
            nueva["nombre"] = "Ana";
            nueva["ecuacion"] = "x=2y";
            Guardar(ruta, nueva);
            Console.WriteLine($"Guardado en {Path.GetFileName(ruta)}:");
            foreach (string linea in File.ReadLines(ruta))
            {
                Console.WriteLine("  " + linea);
            }

            // Añadimos a mano una línea vacía, un comentario y una línea rota, como si alguien editara el fichero
            File.AppendAllLines(ruta, new[] { "", "   # comentario", "sin igual", "  vidas =  7 " });

            var cargada = Cargar(ruta);
            MenuEjercicios.Comprobar(cargada["nivel"] == "4" && cargada["nombre"] == "Ana", "Los datos cargados son los guardados");
            MenuEjercicios.Comprobar(cargada["ecuacion"] == "x=2y", "Un \"=\" dentro del valor no rompe la lectura");
            MenuEjercicios.Comprobar(cargada["vidas"] == "7", "Se ignoran comentarios y líneas rotas, y se quitan espacios");
            MenuEjercicios.Comprobar(PorDefecto["nivel"] == "1", "Los valores por defecto no se han modificado");
        }
        finally
        {
            // finally se ejecuta siempre, también si algo falla: así no dejamos basura en la carpeta temporal
            Directory.Delete(carpeta, recursive: true);
        }
        MenuEjercicios.Comprobar(!Directory.Exists(carpeta), "La carpeta temporal se ha borrado");
    }
}
