// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 10. Diccionarios sin sustos.
// Enunciado:
//  - cuenta las palabras de un texto con TryGetValue (una sola búsqueda por palabra);
//  - demuestra que leer una clave que no existe con [] lanza KeyNotFoundException (en Java, get
//    devuelve null) y usa GetValueOrDefault como alternativa;
//  - usa TryAdd para no machacar un valor existente;
//  - agrupa productos por categoría en un Dictionary<string, List<string>>, creando la lista la
//    primera vez que aparece la categoría;
//  - recorre el diccionario ordenado por frecuencia deconstruyendo cada par en (clave, valor).

class Ejercicio10
{
    public const string Titulo = "Dictionary: TryGetValue, GetValueOrDefault, TryAdd y agrupar";

    public static void Ejecutar()
    {
        string texto = "el perro y el gato y el ratón";
        var frecuencias = new Dictionary<string, int>();
        foreach (string palabra in texto.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            // Si la clave no existe, n vale 0 (el valor por defecto de int)
            frecuencias.TryGetValue(palabra, out int n);
            frecuencias[palabra] = n + 1;   // [] para escribir crea o sustituye
        }
        MenuEjercicios.Comprobar(frecuencias["el"] == 3 && frecuencias["y"] == 2 && frecuencias.Count == 5, "Cuenta 5 palabras distintas: 'el' 3 veces e 'y' 2");

        bool lanzo = false;
        try
        {
            int nada = frecuencias["pato"];
            Console.WriteLine(nada);
        }
        catch (KeyNotFoundException)
        {
            lanzo = true;
        }
        MenuEjercicios.Comprobar(lanzo, "Leer con [] una clave que no existe lanza KeyNotFoundException");
        MenuEjercicios.Comprobar(frecuencias.GetValueOrDefault("pato") == 0 && frecuencias.GetValueOrDefault("pato", -1) == -1, "GetValueOrDefault devuelve 0 o el valor que indiques");

        MenuEjercicios.Comprobar(!frecuencias.TryAdd("el", 100) && frecuencias["el"] == 3, "TryAdd no sustituye una clave que ya existe");
        // frecuencias.Add("el", 100) lanzaría ArgumentException

        // Recorrido ordenado: cada elemento es un KeyValuePair que se puede deconstruir
        foreach (var (palabra, veces) in frecuencias.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key))
        {
            Console.WriteLine($"  {palabra,-6} {veces}");
        }

        var productos = new (string Nombre, string Categoria)[]
        {
            ("Manzana", "Fruta"), ("Leche", "Lácteos"), ("Pera", "Fruta"), ("Yogur", "Lácteos"), ("Pan", "Panadería"),
        };
        var porCategoria = new Dictionary<string, List<string>>();
        foreach (var (nombre, categoria) in productos)
        {
            // out var declara la variable en la misma línea
            if (!porCategoria.TryGetValue(categoria, out var lista))
            {
                lista = new List<string>();
                porCategoria[categoria] = lista;
            }
            lista.Add(nombre);  // lista es la misma referencia que está guardada en el diccionario
        }
        Console.WriteLine("Fruta: " + string.Join(", ", porCategoria["Fruta"]));
        MenuEjercicios.Comprobar(porCategoria.Count == 3 && porCategoria["Fruta"].SequenceEqual(new[] { "Manzana", "Pera" }), "Agrupar crea la lista la primera vez y luego la reutiliza");

        // SortedDictionary mantiene las claves ordenadas (como TreeMap en Java)
        var ordenado = new SortedDictionary<string, int>(frecuencias);
        MenuEjercicios.Comprobar(ordenado.Keys.First() == "el" && ordenado.Keys.Last() == "y", "SortedDictionary recorre las claves en orden alfabético");
    }
}
