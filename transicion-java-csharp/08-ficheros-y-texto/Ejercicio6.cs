// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 6. Registro de eventos con StreamWriter y StreamReader.
// Enunciado: el juego escribe un registro (log) con una línea por evento: "hora|NIVEL|mensaje".
//  - Registrador abre el fichero con un StreamWriter en modo añadir (append) y escribe cada evento;
//  - implementa IDisposable para cerrar el fichero al terminar, y se usa con using;
//  - después, lee el registro línea a línea con StreamReader y cuenta los eventos por nivel;
//  - con File.ReadLines (lectura perezosa) busca el primer error sin leer el fichero entero.
// Escribir con un StreamWriter abierto es mucho más rápido que llamar a File.AppendAllText en cada
// evento, que abre y cierra el fichero cada vez.

class Ejercicio6
{
    public const string Titulo = "StreamWriter y StreamReader: un registro de eventos";

    enum Nivel { Info, Aviso, Error }

    sealed class Registrador : IDisposable
    {
        readonly StreamWriter escritor;
        int segundo;    // Reloj simulado: así las líneas no dependen de la hora real y se pueden comprobar

        public Registrador(string ruta)
        {
            // append: true -> si el fichero existe, se escribe al final en vez de borrarlo
            escritor = new StreamWriter(ruta, append: true);
        }

        public void Escribir(Nivel nivel, string mensaje)
        {
            var hora = TimeSpan.FromSeconds(segundo++);
            // nivel.ToString().ToUpperInvariant() convierte Nivel.Aviso en "AVISO"
            escritor.WriteLine($"{hora:hh\\:mm\\:ss}|{nivel.ToString().ToUpperInvariant()}|{mensaje}");
        }

        public void Dispose() => escritor.Dispose();     // Vacía el búfer en disco y cierra el fichero
    }

    static Dictionary<string, int> ContarPorNivel(string ruta)
    {
        var cuenta = new Dictionary<string, int>();
        using var lector = new StreamReader(ruta);
        string? linea;
        // ReadLine devuelve null al llegar al final del fichero
        while ((linea = lector.ReadLine()) != null)
        {
            string[] partes = linea.Split('|');
            if (partes.Length == 3)
            {
                cuenta[partes[1]] = cuenta.GetValueOrDefault(partes[1]) + 1;
            }
        }
        return cuenta;
    }

    public static void Ejecutar()
    {
        string ruta = Path.Combine(Path.GetTempPath(), $"pmdm-08-ej6-{Guid.NewGuid():N}.log");
        try
        {
            // using con llaves: el registrador se cierra (Dispose) al salir de ellas, antes de leer el fichero
            using (var log = new Registrador(ruta))
            {
                log.Escribir(Nivel.Info, "Partida iniciada");
                log.Escribir(Nivel.Info, "Nivel 1 cargado");
                log.Escribir(Nivel.Aviso, "Textura no encontrada: se usa la de repuesto");
                log.Escribir(Nivel.Error, "Fallo al guardar la partida");
                log.Escribir(Nivel.Info, "Jugador eliminado");
            }

            // Una segunda sesión añade más líneas sin borrar las anteriores
            using (var log = new Registrador(ruta))
            {
                log.Escribir(Nivel.Error, "Mando desconectado");
            }

            foreach (string linea in File.ReadLines(ruta))
            {
                Console.WriteLine("  " + linea);
            }

            var cuenta = ContarPorNivel(ruta);
            MenuEjercicios.Comprobar(cuenta.Values.Sum() == 6, "El registro tiene las 6 líneas de las dos sesiones");
            MenuEjercicios.Comprobar(cuenta["INFO"] == 3 && cuenta["AVISO"] == 1 && cuenta["ERROR"] == 2, "Hay 3 INFO, 1 AVISO y 2 ERROR");

            // File.ReadLines devuelve las líneas según se piden: FirstOrDefault para en cuanto encuentra una
            string? primerError = File.ReadLines(ruta).FirstOrDefault(l => l.Contains("|ERROR|"));
            MenuEjercicios.Comprobar(primerError == "00:00:03|ERROR|Fallo al guardar la partida", "El primer error es el del guardado, en el segundo 3");

            string ultima = File.ReadLines(ruta).Last();
            MenuEjercicios.Comprobar(ultima.StartsWith("00:00:00|ERROR"), "La segunda sesión empieza su reloj en 0 y se añade al final");
        }
        finally
        {
            File.Delete(ruta);      // Delete no falla si el fichero no existe
        }
    }
}
