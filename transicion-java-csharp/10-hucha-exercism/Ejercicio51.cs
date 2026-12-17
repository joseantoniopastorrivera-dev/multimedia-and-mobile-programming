// Ejercicio 51. Día de la semana.
// Enunciado: dada una fecha, devuelve el nombre del día en español.
// DateOnly valida la fecha (lanza una excepción si no existe) y DayOfWeek da el día sin cálculos propios.
public static class Ejercicio51
{
    public const string Titulo = "Día de la semana";

    public static string DiaDeLaSemana(int anio, int mes, int dia)
    {
        var fecha = new DateOnly(anio, mes, dia);
        return fecha.DayOfWeek switch
        {
            DayOfWeek.Monday => "lunes",
            DayOfWeek.Tuesday => "martes",
            DayOfWeek.Wednesday => "miércoles",
            DayOfWeek.Thursday => "jueves",
            DayOfWeek.Friday => "viernes",
            DayOfWeek.Saturday => "sábado",
            _ => "domingo"
        };
    }

    public static bool Comprobar() =>
        DiaDeLaSemana(2026, 12, 17) == "jueves" && DiaDeLaSemana(2000, 1, 1) == "sábado";
}
