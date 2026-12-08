// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 5. Culturas: números y fechas en español y en formato neutro.
// Enunciado: un mismo número se escribe distinto según el idioma: 1234567.5 es "1,234,567.50" en
// inglés y "1.234.567,50" en español. Usa CultureInfo para:
//  - mostrar puntuaciones y fechas en español (es-ES) para el jugador;
//  - guardarlas en formato neutro (InvariantCulture) en ficheros, para leerlas igual en cualquier equipo;
//  - demostrar el error típico: guardar con la cultura del sistema y leer con otra.
// double.Parse("3,5") da 3.5 en un PC en español, pero 35 en uno en inglés (la coma se toma como
// separador de miles). Por eso los ficheros de datos siempre se escriben con InvariantCulture.

using System.Globalization;

class Ejercicio5
{
    public const string Titulo = "CultureInfo: números y fechas según el idioma";

    public static void Ejecutar()
    {
        var espanol = CultureInfo.GetCultureInfo("es-ES");
        var ingles = CultureInfo.GetCultureInfo("en-US");
        var neutra = CultureInfo.InvariantCulture;

        double puntos = 1234567.5;
        // "N2": número con separador de miles y 2 decimales, al estilo de cada cultura
        string enEspanol = puntos.ToString("N2", espanol);
        string enIngles = puntos.ToString("N2", ingles);
        Console.WriteLine($"Puntos: {enEspanol} (es-ES), {enIngles} (en-US), {puntos.ToString(neutra)} (neutra)");

        MenuEjercicios.Comprobar(enEspanol == "1.234.567,50", "En español: punto para los miles y coma para los decimales");
        MenuEjercicios.Comprobar(enIngles == "1,234,567.50", "En inglés: al revés");
        MenuEjercicios.Comprobar(puntos.ToString(neutra) == "1234567.5", "La cultura neutra no agrupa y usa punto: ideal para ficheros");

        // El error típico: un dato guardado en español se lee con reglas inglesas
        string guardado = 3.5.ToString(espanol);                    // "3,5"
        double malLeido = double.Parse(guardado, ingles);            // La coma se toma como separador de miles
        double bienLeido = double.Parse(3.5.ToString(neutra), neutra);
        Console.WriteLine($"\"{guardado}\" leído en inglés da {malLeido.ToString(neutra)}; con la cultura neutra se recupera {bienLeido.ToString(neutra)}");
        MenuEjercicios.Comprobar(malLeido == 35, "Guardar en español y leer en inglés convierte 3,5 en 35");
        MenuEjercicios.Comprobar(bienLeido == 3.5, "Guardar y leer con InvariantCulture conserva el 3.5");

        // Fechas: un formato propio con nombres de mes en el idioma elegido
        var fecha = new DateTime(2026, 12, 8, 18, 30, 0);
        string larga = fecha.ToString("dddd, d 'de' MMMM 'de' yyyy", espanol);
        Console.WriteLine($"Fecha para el jugador: {larga}");
        MenuEjercicios.Comprobar(larga == "martes, 8 de diciembre de 2026", "La fecha larga sale en español");
        MenuEjercicios.Comprobar(fecha.ToString("MMMM", ingles) == "December", "El mismo mes en inglés es December");

        // ISO 8601 ("o"): formato estándar para guardar fechas; se lee igual en cualquier país
        string iso = fecha.ToString("o", neutra);
        DateTime recuperada = DateTime.Parse(iso, neutra, DateTimeStyles.RoundtripKind);
        Console.WriteLine($"Fecha para el fichero: {iso}");
        MenuEjercicios.Comprobar(iso.StartsWith("2026-12-08T18:30:00") && recuperada == fecha, "El formato ISO 8601 guarda y recupera la fecha exacta");

        // Comparar textos con tildes: Ordinal compara códigos de carácter; la cultura sabe que á va con a
        var nombres = new List<string> { "Zoe", "Álvaro", "Ana" };
        var ordinal = nombres.Order(StringComparer.Ordinal).ToList();
        var cultural = nombres.Order(StringComparer.Create(espanol, ignoreCase: false)).ToList();
        Console.WriteLine($"Orden ordinal: {string.Join(", ", ordinal)}; orden en español: {string.Join(", ", cultural)}");
        MenuEjercicios.Comprobar(ordinal[^1] == "Álvaro", "Con Ordinal, «Álvaro» va al final: la Á tiene un código mayor que la Z");
        MenuEjercicios.Comprobar(cultural.SequenceEqual(new[] { "Álvaro", "Ana", "Zoe" }), "Con la cultura española, «Álvaro» va antes que «Ana»");
    }
}
