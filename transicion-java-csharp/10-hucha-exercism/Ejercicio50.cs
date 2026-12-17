// Ejercicio 50. Reloj: hora normalizada.
// Enunciado: dadas horas y minutos (que pueden ser negativos o pasarse de 24 h), devuelve la hora del día en formato HH:mm.
// Se convierte todo a minutos, se reduce módulo 1440 (minutos de un día) y se vuelve a separar en horas y minutos.
public static class Ejercicio50
{
    public const string Titulo = "Reloj: hora normalizada";

    public static string Hora(int horas, int minutos)
    {
        int total = ((horas * 60 + minutos) % 1440 + 1440) % 1440;
        return $"{total / 60:D2}:{total % 60:D2}";
    }

    public static bool Comprobar() =>
        Hora(8, 0) == "08:00" && Hora(25, 160) == "03:40" && Hora(0, -1) == "23:59";
}
