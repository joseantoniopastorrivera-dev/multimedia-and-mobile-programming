// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 11. StringBuilder, formatos y cadenas especiales.
// Enunciado:
//  - genera un ticket de compra con StringBuilder, con columnas alineadas mediante el formato
//    {valor,ancho}: negativo alinea a la izquierda y positivo a la derecha;
//  - formatea los importes con dos decimales en la cultura que se pida (en España 1.234,50 y en
//    formato internacional 1,234.50);
//  - comprueba que todas las líneas del ticket miden lo mismo;
//  - compara una ruta escrita con cadena literal (@"...") y con escapes, y un JSON escrito con una
//    cadena sin escapes de tres comillas.
// En Java, String.format("%-18s%4d", ...) hace lo mismo que {0,-18}{1,4}.

using System.Globalization;
using System.Text;

class Ejercicio11
{
    public const string Titulo = "StringBuilder y formato: ticket alineado en dos culturas";

    record Linea(string Articulo, int Unidades, decimal Precio);

    const int Ancho = 36;

    static string GenerarTicket(List<Linea> lineas, CultureInfo cultura)
    {
        // StringBuilder: un buffer que crece sin crear una cadena nueva en cada +
        var sb = new StringBuilder();
        sb.AppendLine(new string('=', Ancho));
        // 18 + 4 + 14 = 36 caracteres
        sb.AppendLine(string.Format(cultura, "{0,-18}{1,4}{2,14}", "Artículo", "Uds", "Importe"));
        sb.AppendLine(new string('-', Ancho));

        decimal total = 0;
        foreach (Linea l in lineas)
        {
            decimal importe = l.Unidades * l.Precio;
            total += importe;
            // N2: número con separador de miles y dos decimales, según la cultura
            sb.AppendLine(string.Format(cultura, "{0,-18}{1,4}{2,14:N2}", l.Articulo, l.Unidades, importe));
        }

        sb.AppendLine(new string('-', Ancho));
        sb.AppendLine(string.Format(cultura, "{0,-22}{1,14:N2}", "TOTAL", total));
        sb.Append(new string('=', Ancho));
        return sb.ToString();
    }

    public static void Ejecutar()
    {
        var lineas = new List<Linea>
        {
            new("Portátil", 1, 1199.00m),
            new("Ratón", 2, 17.75m),
            new("Cable HDMI", 3, 0.50m),
        };

        string ticketEs = GenerarTicket(lineas, new CultureInfo("es-ES"));
        string ticketInvariante = GenerarTicket(lineas, CultureInfo.InvariantCulture);
        Console.WriteLine(ticketEs);

        string[] filas = ticketEs.Split(Environment.NewLine);
        MenuEjercicios.Comprobar(filas.All(f => f.Length == Ancho), $"Todas las líneas miden {Ancho} caracteres");
        MenuEjercicios.Comprobar(ticketEs.Contains("1.236,00") && ticketEs.Contains("35,50"), "En español: punto de miles y coma decimal");
        MenuEjercicios.Comprobar(ticketInvariante.Contains("1,236.00") && ticketInvariante.Contains("1,199.00"), "En la cultura invariante: coma de miles y punto decimal");

        // Cadena literal: la barra invertida no escapa nada
        string ruta1 = "C:\\Users\\alumno\\juego";
        string ruta2 = @"C:\Users\alumno\juego";
        MenuEjercicios.Comprobar(ruta1 == ruta2, "@\"...\" evita duplicar las barras de las rutas");

        // Cadena sin escapes (C# 11): las comillas van tal cual; la sangría de la última línea se quita
        string json = """
            {"nombre": "Ana", "nivel": 3}
            """;
        MenuEjercicios.Comprobar(json == "{\"nombre\": \"Ana\", \"nivel\": 3}", "Las cadenas de tres comillas no necesitan escapar las comillas");

        // Interpolación con formato y alineación dentro de $"..."
        string celda = $"[{"x",-3}|{7,3:D2}]";
        MenuEjercicios.Comprobar(celda == "[x  | 07]", "La interpolación admite ancho y formato: {valor,ancho:formato}");
    }
}
