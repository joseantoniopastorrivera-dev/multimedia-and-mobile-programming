// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 13. Parámetros ref, out e in, y tuplas.
// Enunciado:
//  - escribe IntentarDividir(a, b, out cociente, out resto), que devuelva false si b es 0;
//  - escribe Estadisticas(datos), que devuelva a la vez el mínimo, el máximo y la media en una tupla
//    con nombres, y recógelos deconstruyendo la tupla;
//  - escribe Intercambiar<T>(ref a, ref b) con una sola línea;
//  - escribe Distancia(in p, in q) con un struct de solo lectura;
//  - demuestra la diferencia entre cambiar el contenido de un array recibido, reasignarlo y
//    reasignarlo con ref.
// En Java todo se pasa por valor y para devolver varios datos hay que crear una clase.

class Ejercicio13
{
    public const string Titulo = "ref, out, in y tuplas: devolver varios valores";

    readonly struct Punto
    {
        public double X { get; }
        public double Y { get; }

        public Punto(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // out: el método está obligado a dar valor a esos parámetros antes de salir
    static bool IntentarDividir(int a, int b, out int cociente, out int resto)
    {
        if (b == 0)
        {
            cociente = 0;
            resto = 0;
            return false;
        }
        cociente = a / b;
        resto = a % b;
        return true;
    }

    // Tupla con nombres como tipo de retorno
    static (int Minimo, int Maximo, double Media) Estadisticas(int[] datos)
    {
        return (datos.Min(), datos.Max(), datos.Average());
    }

    // ref: el método recibe las variables originales; la tupla hace el intercambio en una línea
    static void Intercambiar<T>(ref T a, ref T b) => (a, b) = (b, a);

    // in: se pasa por referencia (sin copiar el struct) pero el método no puede modificarlo
    static double Distancia(in Punto p, in Punto q) => Math.Sqrt(Math.Pow(q.X - p.X, 2) + Math.Pow(q.Y - p.Y, 2));

    static void Duplicar(int[] numeros)
    {
        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] *= 2;    // Cambia el contenido: se ve fuera
        }
    }

    static void Reasignar(int[] numeros) => numeros = new[] { 0 };          // Cambia solo la copia local de la referencia
    static void ReasignarConRef(ref int[] numeros) => numeros = new[] { 0 }; // Cambia la variable de quien llama

    public static void Ejecutar()
    {
        // out var declara las variables en la propia llamada; _ descarta lo que no interesa
        bool ok = IntentarDividir(17, 5, out int cociente, out int resto);
        MenuEjercicios.Comprobar(ok && cociente == 3 && resto == 2, "17 entre 5 da cociente 3 y resto 2 por parámetros out");
        MenuEjercicios.Comprobar(!IntentarDividir(1, 0, out _, out _), "Dividir entre 0 devuelve false en lugar de lanzar excepción");

        // Mismo patrón que int.TryParse
        MenuEjercicios.Comprobar(int.TryParse("42", out int n) && n == 42 && !int.TryParse("4x", out _), "int.TryParse usa el mismo patrón con out");

        var estadisticas = Estadisticas(new[] { 4, 8, 1, 7 });
        Console.WriteLine($"Mínimo {estadisticas.Minimo}, máximo {estadisticas.Maximo}, media {estadisticas.Media}");
        var (minimo, maximo, _) = Estadisticas(new[] { 4, 8, 1, 7 });   // Deconstrucción
        MenuEjercicios.Comprobar(minimo == 1 && maximo == 8 && estadisticas.Media == 5, "La tupla devuelve mínimo, máximo y media a la vez");

        string izquierda = "izq", derecha = "der";
        Intercambiar(ref izquierda, ref derecha);
        MenuEjercicios.Comprobar(izquierda == "der" && derecha == "izq", "Intercambiar con ref cambia las variables de fuera");

        var origen = new Punto(0, 0);
        var destino = new Punto(3, 4);
        MenuEjercicios.Comprobar(Distancia(in origen, in destino) == 5, "Distancia con parámetros in");

        int[] datos = { 1, 2, 3 };
        Duplicar(datos);
        MenuEjercicios.Comprobar(datos.SequenceEqual(new[] { 2, 4, 6 }), "Cambiar el contenido de un array recibido se ve fuera (igual que en Java)");
        Reasignar(datos);
        MenuEjercicios.Comprobar(datos.Length == 3, "Reasignar el parámetro no cambia el array de fuera (igual que en Java)");
        ReasignarConRef(ref datos);
        MenuEjercicios.Comprobar(datos.Length == 1, "Con ref sí se cambia la variable de fuera (en Java no se puede)");
    }
}
