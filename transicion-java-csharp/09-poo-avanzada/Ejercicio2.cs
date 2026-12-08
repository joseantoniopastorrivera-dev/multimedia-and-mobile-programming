// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 2. override frente a new, y sealed.
// Enunciado: demuestra con código la diferencia entre sobrescribir y ocultar un método:
//  - override: la llamada depende del tipo REAL del objeto, aunque la variable sea de la clase base;
//  - new: la llamada depende del tipo de la VARIABLE; con una variable de la base se ejecuta el de la base;
//  - sealed override: una subclase sobrescribe un método y prohíbe que sus hijas lo vuelvan a sobrescribir.
// En Java todos los métodos se comportan como override. En C#, si escribes en una subclase un método
// con el mismo nombre sin override, el compilador avisa (CS0114) y lo trata como new.
// Ocultar con new casi siempre es un error de diseño: aquí se usa solo para ver la diferencia.

class Ejercicio2
{
    public const string Titulo = "override frente a new, y sealed";

    class Enemigo
    {
        public virtual string Grito() => "...";
        public string Tipo() => "enemigo";
    }

    class Zombi : Enemigo
    {
        public override string Grito() => "¡Cerebros!";
        // new: oculta Tipo() de la base. No es polimorfismo: solo se usa con variables de tipo Zombi
        public new string Tipo() => "zombi";
    }

    class ZombiJefe : Zombi
    {
        // sealed: a partir de aquí nadie puede volver a sobrescribir Grito()
        public sealed override string Grito() => "¡CEREBROS!";
    }

    // Esto no compilaría (CS0239), porque Grito() está sellado en ZombiJefe:
    // class ZombiJefeFinal : ZombiJefe { public override string Grito() => "..."; }

    public static void Ejecutar()
    {
        Zombi comoZombi = new Zombi();
        Enemigo comoEnemigo = comoZombi;            // El mismo objeto visto a través de una variable de la base

        Console.WriteLine($"Variable Zombi:   Grito = {comoZombi.Grito()}, Tipo = {comoZombi.Tipo()}");
        Console.WriteLine($"Variable Enemigo: Grito = {comoEnemigo.Grito()}, Tipo = {comoEnemigo.Tipo()}");

        MenuEjercicios.Comprobar(comoEnemigo.Grito() == "¡Cerebros!", "override: con variable de la base se ejecuta el método del objeto real");
        MenuEjercicios.Comprobar(comoEnemigo.Tipo() == "enemigo", "new: con variable de la base se ejecuta el método de la base");
        MenuEjercicios.Comprobar(comoZombi.Tipo() == "zombi", "new: con variable de la subclase se ejecuta el nuevo");

        Enemigo jefe = new ZombiJefe();
        MenuEjercicios.Comprobar(jefe.Grito() == "¡CEREBROS!", "El override sellado también es polimórfico");

        // Con reflexión se puede consultar cómo está declarado cada método
        var metodo = typeof(ZombiJefe).GetMethod(nameof(ZombiJefe.Grito))!;
        MenuEjercicios.Comprobar(metodo.IsFinal && metodo.IsVirtual, "Grito() en ZombiJefe es virtual pero final (sealed)");

        // Una lista de la base mezclando tipos: solo los métodos override cambian según el objeto
        var horda = new List<Enemigo> { new Enemigo(), new Zombi(), new ZombiJefe() };
        string gritos = string.Join(" ", horda.Select(e => e.Grito()));
        string tipos = string.Join(" ", horda.Select(e => e.Tipo()));
        Console.WriteLine($"Horda: {gritos} | {tipos}");
        MenuEjercicios.Comprobar(gritos == "... ¡Cerebros! ¡CEREBROS!" && tipos == "enemigo enemigo enemigo", "En la lista de Enemigo, Grito cambia y Tipo no");
    }
}
