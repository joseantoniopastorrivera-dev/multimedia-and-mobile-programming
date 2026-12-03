// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 3. LINQ en lugar de streams.
// Enunciado: con una lista de alumnos (nombre, grupo y nota) obtén, usando LINQ:
//  - los nombres de los aprobados ordenados de mayor a menor nota (Where, OrderByDescending, Select);
//  - la nota media (Average) y el alumno con la mejor nota (MaxBy);
//  - si hay algún 10 (Any), si todos tienen nota válida (All) y cuántos suspensos hay en el grupo B (Count);
//  - los tres primeros por orden alfabético (OrderBy y Take).
// Demuestra también que una consulta LINQ es perezosa: no se ejecuta hasta que se recorre.
// Equivalencias con Java: filter = Where, map = Select, sorted = OrderBy, limit = Take, collect = ToList.

class Ejercicio3
{
    public const string Titulo = "LINQ: filtrar, ordenar y agregar como con los streams de Java";

    // record: clase de datos en una línea (ver el ejercicio 19)
    record Alumno(string Nombre, string Grupo, double Nota);

    public static void Ejecutar()
    {
        var alumnos = new List<Alumno>
        {
            new("Ana", "A", 8.5),
            new("Luis", "A", 4),
            new("Sara", "B", 9.5),
            new("Hugo", "B", 3.5),
            new("Eva", "A", 6),
            new("Iker", "B", 7),
        };

        // Cada método recibe una lambda; a => a.Nota >= 5 es el Predicate de Java
        List<string> aprobados = alumnos
            .Where(a => a.Nota >= 5)
            .OrderByDescending(a => a.Nota)
            .Select(a => a.Nombre)
            .ToList();
        Console.WriteLine("Aprobados: " + string.Join(", ", aprobados));
        MenuEjercicios.Comprobar(aprobados.SequenceEqual(new[] { "Sara", "Ana", "Iker", "Eva" }), "Aprobados de mayor a menor nota");

        double media = alumnos.Average(a => a.Nota);
        Console.WriteLine($"Media: {media:F2}");
        MenuEjercicios.Comprobar(Math.Abs(media - 38.5 / 6) < 1e-9, "La media es 38,5 / 6");

        // MaxBy devuelve el elemento entero, no solo la nota (Max devolvería solo el número)
        Alumno? mejor = alumnos.MaxBy(a => a.Nota);
        MenuEjercicios.Comprobar(mejor?.Nombre == "Sara", "La mejor nota es la de Sara");

        MenuEjercicios.Comprobar(!alumnos.Any(a => a.Nota == 10), "Nadie tiene un 10 (Any)");
        MenuEjercicios.Comprobar(alumnos.All(a => a.Nota is >= 0 and <= 10), "Todas las notas están entre 0 y 10 (All)");
        MenuEjercicios.Comprobar(alumnos.Count(a => a.Grupo == "B" && a.Nota < 5) == 1, "Hay un suspenso en el grupo B (Count con condición)");

        var primeros = alumnos.OrderBy(a => a.Nombre).Take(3).Select(a => a.Nombre);
        MenuEjercicios.Comprobar(string.Join(",", primeros) == "Ana,Eva,Hugo", "Los tres primeros por orden alfabético");

        // Ejecución diferida: la consulta guarda "cómo" calcular, no el resultado
        var sobresalientes = alumnos.Where(a => a.Nota >= 9);
        int antes = sobresalientes.Count();
        alumnos.Add(new Alumno("Zoe", "A", 9.5));
        int despues = sobresalientes.Count();
        MenuEjercicios.Comprobar(antes == 1 && despues == 2, "La consulta se recalcula al recorrerla: ve a Zoe aunque se añadió después");
    }
}
