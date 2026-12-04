// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 4. Delegados, Func, Action y lambdas.
// Enunciado:
//  - declara un delegado propio Operacion y asígnale un método;
//  - crea una calculadora con un Dictionary<char, Func<double, double, double>> que asocie cada
//    operador con su lambda, y evalúa expresiones como "3 * 4";
//  - escribe AplicarVeces(f, n, x), que aplica una función n veces (función de orden superior);
//  - escribe Componer(f, g), que devuelve una función nueva;
//  - crea un contador con una lambda que recuerda una variable local (clausura);
//  - suma dos métodos a un mismo Action con += (delegado multicast).
// En Java se usan interfaces funcionales (Function, BiFunction, Consumer); en C# los delegados son tipos.

using System.Globalization;

class Ejercicio4
{
    public const string Titulo = "Delegados, Func y Action: calculadora con un diccionario de lambdas";

    // Un delegado es un tipo que representa "un método con esta firma"
    delegate double Operacion(double a, double b);

    static double Sumar(double a, double b) => a + b;

    // Func<entrada1, entrada2, salida>: el último tipo es siempre el de retorno
    static readonly Dictionary<char, Func<double, double, double>> operaciones = new()
    {
        ['+'] = (a, b) => a + b,
        ['-'] = (a, b) => a - b,
        ['*'] = (a, b) => a * b,
        // throw puede ir dentro de una expresión en C#
        ['/'] = (a, b) => b == 0 ? throw new DivideByZeroException() : a / b,
        // Un método que encaja con la firma también vale como valor
        ['^'] = Math.Pow,
    };

    static double Evaluar(string expresion)
    {
        string[] partes = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        // InvariantCulture: el punto es siempre el separador decimal, aunque el sistema esté en español
        double a = double.Parse(partes[0], CultureInfo.InvariantCulture);
        double b = double.Parse(partes[2], CultureInfo.InvariantCulture);
        // El operador tiene que ser un solo carácter: con partes[1][0], "**" se tomaría como '*'
        if (partes[1].Length != 1 || !operaciones.TryGetValue(partes[1][0], out var operar))
        {
            throw new ArgumentException($"Operador desconocido: {partes[1]}");
        }
        return operar(a, b);
    }

    // Recibe una función como parámetro
    static int AplicarVeces(Func<int, int> f, int veces, int x)
    {
        for (int i = 0; i < veces; i++)
        {
            x = f(x);
        }
        return x;
    }

    // Devuelve una función: primero f y luego g
    static Func<int, int> Componer(Func<int, int> f, Func<int, int> g) => x => g(f(x));

    // La lambda "captura" la variable cuenta: sigue viva después de que el método termine
    static Func<int> CrearContador()
    {
        int cuenta = 0;
        return () => ++cuenta;
    }

    public static void Ejecutar()
    {
        Operacion op = Sumar;
        MenuEjercicios.Comprobar(op(2, 3) == 5, "Un delegado guarda una referencia a un método y se llama como él");

        foreach (string expresion in new[] { "3 * 4", "10 / 4", "2 ^ 10", "7 - 9.5" })
        {
            Console.WriteLine($"{expresion} = {Evaluar(expresion)}");
        }
        MenuEjercicios.Comprobar(Evaluar("3 * 4") == 12 && Evaluar("2 ^ 10") == 1024 && Evaluar("10 / 4") == 2.5, "La calculadora busca la lambda en el diccionario");

        bool lanzo = false;
        try
        {
            Evaluar("1 / 0");
        }
        catch (DivideByZeroException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Dividir entre cero lanza la excepción desde dentro de la lambda");

        lanzo = false;
        try
        {
            Evaluar("3 ** 4");
        }
        catch (ArgumentException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Un operador de más de un carácter se rechaza");

        Func<int, int> doble = x => x * 2;
        MenuEjercicios.Comprobar(AplicarVeces(doble, 3, 1) == 8, "Aplicar 'doble' 3 veces a 1 da 8");

        Func<int, int> dobleMasUno = Componer(doble, x => x + 1);
        MenuEjercicios.Comprobar(dobleMasUno(5) == 11, "Componer(doble, +1) aplicado a 5 da 11");

        Func<int> contador = CrearContador();
        contador();
        contador();
        MenuEjercicios.Comprobar(contador() == 3, "La clausura recuerda la variable entre llamadas");

        // Multicast: un Action puede guardar varios métodos y los llama todos en orden
        var registro = new List<string>();
        Action<string> avisar = m => registro.Add("pantalla: " + m);
        avisar += m => registro.Add("fichero: " + m);
        avisar("guardado");
        MenuEjercicios.Comprobar(registro.Count == 2 && registro[1] == "fichero: guardado", "Con += un Action llama a los dos métodos");
    }
}
