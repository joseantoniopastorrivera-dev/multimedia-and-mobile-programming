// Ejercicio 02. Año bisiesto.
// Enunciado: un año es bisiesto si es divisible entre 4, salvo los divisibles entre 100,
// que solo lo son si también son divisibles entre 400.
// Las comprobaciones se encadenan con && y || respetando ese orden de excepciones.
public static class Ejercicio02
{
    public const string Titulo = "Año bisiesto";

    public static bool EsBisiesto(int anio) =>
        anio % 4 == 0 && (anio % 100 != 0 || anio % 400 == 0);

    public static bool Comprobar() =>
        EsBisiesto(1996) && EsBisiesto(2000) && !EsBisiesto(1900) && !EsBisiesto(2026);
}
