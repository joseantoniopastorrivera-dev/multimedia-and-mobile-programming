// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 5. IComparable<T> e IComparer<T>: ordenar personajes.
// Enunciado: una clase Heroe con nombre, nivel y experiencia.
//  - Heroe implementa IComparable<Heroe>: su orden "natural" es por nivel, de mayor a menor,
//    y a igual nivel por nombre (así List.Sort() sin argumentos ya sabe ordenarlos);
//  - PorExperiencia implementa IComparer<Heroe>: un orden alternativo que se pasa a Sort;
//  - Comparer<Heroe>.Create(lambda) crea otro comparador en una línea;
//  - con LINQ, OrderBy(...).ThenBy(...) ordena sin modificar la lista original.
// CompareTo devuelve un número negativo si this va antes, 0 si da igual y positivo si va después.
// Es lo mismo que Comparable y Comparator en Java.

class Ejercicio5
{
    public const string Titulo = "IComparable<T> e IComparer<T>: ordenar héroes";

    class Heroe : IComparable<Heroe>
    {
        public string Nombre { get; }
        public int Nivel { get; }
        public int Experiencia { get; }

        public Heroe(string nombre, int nivel, int experiencia)
        {
            Nombre = nombre;
            Nivel = nivel;
            Experiencia = experiencia;
        }

        public int CompareTo(Heroe? otro)
        {
            if (otro is null)
            {
                return 1;       // Convención de .NET: cualquier objeto es mayor que null (null va primero)
            }
            // Comparar al revés (otro con this) ordena de mayor a menor
            int porNivel = otro.Nivel.CompareTo(Nivel);
            return porNivel != 0 ? porNivel : string.CompareOrdinal(Nombre, otro.Nombre);
        }

        public override string ToString() => $"{Nombre}(nv{Nivel},{Experiencia}xp)";
    }

    class PorExperiencia : IComparer<Heroe>
    {
        public int Compare(Heroe? a, Heroe? b) => (a?.Experiencia ?? 0).CompareTo(b?.Experiencia ?? 0);
    }

    static string Nombres(IEnumerable<Heroe> heroes) => string.Join(",", heroes.Select(h => h.Nombre));

    public static void Ejecutar()
    {
        var heroes = new List<Heroe>
        {
            new("Mia", 5, 900), new("Leo", 7, 1500), new("Ana", 5, 1200), new("Bea", 7, 800), new("Iker", 3, 2000),
        };

        var natural = new List<Heroe>(heroes);
        natural.Sort();     // Usa CompareTo
        Console.WriteLine($"Orden natural: {string.Join(" ", natural)}");
        MenuEjercicios.Comprobar(Nombres(natural) == "Bea,Leo,Ana,Mia,Iker", "Orden natural: nivel de mayor a menor y, a igual nivel, por nombre");

        var porXp = new List<Heroe>(heroes);
        porXp.Sort(new PorExperiencia());
        MenuEjercicios.Comprobar(Nombres(porXp) == "Bea,Mia,Ana,Leo,Iker", "Con IComparer: por experiencia de menor a mayor");

        var porLargo = new List<Heroe>(heroes);
        // Comparer.Create recibe una lambda (a, b) => int
        porLargo.Sort(Comparer<Heroe>.Create((a, b) => b.Nombre.Length.CompareTo(a.Nombre.Length)));
        MenuEjercicios.Comprobar(porLargo[0].Nombre == "Iker", "Con Comparer.Create: el nombre más largo primero");

        var linq = heroes.OrderBy(h => h.Nivel).ThenByDescending(h => h.Experiencia).ToList();
        MenuEjercicios.Comprobar(Nombres(linq) == "Iker,Ana,Mia,Leo,Bea", "OrderBy y ThenByDescending: nivel ascendente y más experiencia primero");
        MenuEjercicios.Comprobar(Nombres(heroes) == "Mia,Leo,Ana,Bea,Iker", "La lista original no ha cambiado (se ordenaron copias)");

        // Con IComparable, Max y Min de LINQ funcionan sin indicar ninguna clave
        MenuEjercicios.Comprobar(heroes.Min()!.Nombre == "Bea", "Min() devuelve el primero según el orden natural");
        MenuEjercicios.Comprobar(new Heroe("Zoe", 1, 0).CompareTo(null) > 0, "Comparado con null, cualquier héroe va después (convención de .NET)");
    }
}
