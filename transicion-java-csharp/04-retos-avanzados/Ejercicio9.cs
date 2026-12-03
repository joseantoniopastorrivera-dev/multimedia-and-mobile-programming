// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 9. Iteradores con yield return.
// Enunciado:
//  - escribe Fibonacci(), una secuencia infinita, y toma los 10 primeros con Take;
//  - escribe Primos(), también infinita, y suma los menores que 20 con TakeWhile;
//  - escribe Rango(desde, hasta, paso) y comprueba que su excepción por paso no válido no salta al
//    llamarlo, sino al recorrerlo;
//  - demuestra con una traza que el código de un iterador se ejecuta a trozos, a medida que se pide
//    cada elemento.
// En Java habría que implementar Iterator<T> con hasNext() y next() a mano. Las corrutinas de Unity
// (IEnumerator con yield return) usan esta misma idea para repartir trabajo entre fotogramas.

class Ejercicio9
{
    public const string Titulo = "yield return: secuencias infinitas y ejecución perezosa";

    static IEnumerable<long> Fibonacci()
    {
        long a = 0, b = 1;
        while (true)    // No se cuelga: solo avanza cuando alguien pide el siguiente
        {
            yield return a;
            (a, b) = (b, a + b);    // Intercambio con tuplas, sin variable auxiliar
        }
    }

    static IEnumerable<int> Primos()
    {
        for (int n = 2; ; n++)
        {
            bool esPrimo = true;
            for (int d = 2; d * d <= n && esPrimo; d++)
            {
                esPrimo = n % d != 0;
            }
            if (esPrimo)
            {
                yield return n;
            }
        }
    }

    static IEnumerable<int> Rango(int desde, int hasta, int paso)
    {
        if (paso <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(paso));
        }
        for (int i = desde; i <= hasta; i += paso)
        {
            yield return i;
        }
    }

    static IEnumerable<int> ConTraza(List<string> traza)
    {
        traza.Add("empieza");
        yield return 1;
        traza.Add("después del 1");
        yield return 2;
        traza.Add("termina");
    }

    public static void Ejecutar()
    {
        List<long> fib = Fibonacci().Take(10).ToList();
        Console.WriteLine("Fibonacci: " + string.Join(" ", fib));
        MenuEjercicios.Comprobar(fib.SequenceEqual(new long[] { 0, 1, 1, 2, 3, 5, 8, 13, 21, 34 }), "Los 10 primeros de Fibonacci");
        MenuEjercicios.Comprobar(Fibonacci().ElementAt(50) == 12586269025L, "Fibonacci(50) cabe en un long");

        MenuEjercicios.Comprobar(Primos().TakeWhile(p => p < 20).Sum() == 77, "Los primos menores que 20 suman 77");
        MenuEjercicios.Comprobar(Primos().Skip(9).First() == 29, "El décimo primo es 29");

        MenuEjercicios.Comprobar(Rango(0, 10, 5).SequenceEqual(new[] { 0, 5, 10 }), "Rango(0, 10, 5) da 0, 5 y 10");

        // Llamar al método no ejecuta nada de su cuerpo: solo crea el iterador
        IEnumerable<int> malo = Rango(1, 5, 0);
        bool lanzo = false;
        try
        {
            malo.ToList();  // Aquí sí se ejecuta, y aquí salta la excepción
        }
        catch (ArgumentOutOfRangeException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "La excepción salta al recorrer, no al llamar al método");

        var traza = new List<string>();
        IEnumerable<int> secuencia = ConTraza(traza);
        MenuEjercicios.Comprobar(traza.Count == 0, "Crear el iterador no ejecuta nada");
        secuencia.First();
        MenuEjercicios.Comprobar(traza.SequenceEqual(new[] { "empieza" }), "First() ejecuta solo hasta el primer yield return");
        secuencia.ToList();
        MenuEjercicios.Comprobar(traza.Count == 4 && traza[^1] == "termina", "Recorrerlo entero vuelve a empezar y llega al final");
    }
}
