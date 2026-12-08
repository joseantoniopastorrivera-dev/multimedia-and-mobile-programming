// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 1. Clases abstractas, virtual, override y base.
// Enunciado: crea una jerarquía de personajes de un juego de rol:
//  - Personaje es abstracta: no se puede crear un "personaje" genérico, solo guerreros, magos...;
//  - Atacar() es abstract: cada subclase está obligada a escribirlo;
//  - RecibirDano(d) es virtual: por defecto resta la vida, pero el Guerrero lo sobrescribe para
//    aplicar su armadura y luego llama a la versión de la base con base.RecibirDano(...);
//  - ToString() se sobrescribe en la base y usa el nombre de la clase real con GetType().Name.
// Recorre una lista de Personaje: cada uno ataca a su manera (polimorfismo).
// Diferencia con Java: en C# los métodos NO son virtuales por defecto. Hay que marcarlos con virtual
// en la base y con override en la subclase; si no, no se sobrescriben.

class Ejercicio1
{
    public const string Titulo = "Clases abstractas, virtual, override y base";

    abstract class Personaje
    {
        public string Nombre { get; }
        public int Vida { get; protected set; }     // protected set: solo las subclases pueden cambiarla

        // Constructor protected: solo lo llaman las subclases, con : base(...)
        protected Personaje(string nombre, int vida)
        {
            Nombre = nombre;
            Vida = vida;
        }

        public abstract int Atacar();

        public virtual void RecibirDano(int dano) => Vida = Math.Max(0, Vida - dano);

        public override string ToString() => $"{GetType().Name} {Nombre} ({Vida} PV)";
    }

    class Guerrero : Personaje
    {
        public int Armadura { get; }

        public Guerrero(string nombre, int armadura) : base(nombre, 120) => Armadura = armadura;

        public override int Atacar() => 15;

        public override void RecibirDano(int dano)
        {
            // La armadura reduce el daño, pero siempre entra al menos 1
            base.RecibirDano(Math.Max(1, dano - Armadura));
        }
    }

    class Mago : Personaje
    {
        public int Mana { get; private set; } = 30;

        public Mago(string nombre) : base(nombre, 70) { }

        // Con maná lanza una bola de fuego (25); sin maná golpea con el bastón (5)
        public override int Atacar()
        {
            if (Mana >= 10)
            {
                Mana -= 10;
                return 25;
            }
            return 5;
        }
    }

    class Arquero : Personaje
    {
        int flechas;
        public Arquero(string nombre, int flechas) : base(nombre, 90) => this.flechas = flechas;

        public override int Atacar() => flechas-- > 0 ? 12 : 3;
    }

    public static void Ejecutar()
    {
        // La lista es de Personaje, pero cada elemento sabe qué es en realidad
        var grupo = new List<Personaje> { new Guerrero("Brog", 4), new Mago("Lira"), new Arquero("Ayla", 2) };

        var danos = new List<int>();
        for (int ronda = 1; ronda <= 4; ronda++)
        {
            int total = grupo.Sum(p => p.Atacar());     // Cada uno llama a SU Atacar()
            danos.Add(total);
        }
        Console.WriteLine($"Daño del grupo por ronda: {string.Join(", ", danos)}");
        MenuEjercicios.Comprobar(danos.SequenceEqual(new[] { 52, 52, 43, 23 }), "Cada personaje ataca a su manera y se le acaban maná y flechas");

        foreach (var p in grupo)
        {
            p.RecibirDano(10);
            Console.WriteLine("  " + p);
        }
        MenuEjercicios.Comprobar(grupo[0].Vida == 114, "El guerrero con armadura 4 solo pierde 6 de 10");
        MenuEjercicios.Comprobar(grupo[1].Vida == 60, "El mago usa la versión de la base y pierde 10");

        grupo[0].RecibirDano(2);
        MenuEjercicios.Comprobar(grupo[0].Vida == 113, "Aunque la armadura sea mayor que el daño, entra al menos 1");
        MenuEjercicios.Comprobar(grupo[2].ToString() == "Arquero Ayla (80 PV)", "ToString de la base usa el nombre de la clase real");
        MenuEjercicios.Comprobar(typeof(Personaje).IsAbstract, "Personaje es abstracta: new Personaje(...) no compilaría");
    }
}
