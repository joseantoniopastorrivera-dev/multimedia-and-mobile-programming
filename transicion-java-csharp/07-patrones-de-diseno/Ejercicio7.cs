// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 7. Decorator: mejoras de arma que se apilan.
// Enunciado: un arma básica tiene daño y descripción (interfaz IArma). Las mejoras la "envuelven":
//  - Afilada: +5 de daño;
//  - DeFuego: daño x1.5 (redondeando hacia abajo) y añade "de fuego" a la descripción;
//  - Doble: ataca dos veces (daño x2).
// Cada mejora es a su vez un IArma que contiene otro IArma, así que se pueden combinar en cualquier
// orden y cantidad sin crear una clase por cada combinación (EspadaAfiladaDeFuegoDoble...).
// Comprueba que el orden importa: afilar y después encantar no da lo mismo que al revés.

class Ejercicio7
{
    public const string Titulo = "Decorator: mejoras de arma que se apilan";

    interface IArma
    {
        int Dano { get; }
        string Descripcion { get; }
    }

    class Espada : IArma
    {
        public int Dano => 10;
        public string Descripcion => "Espada";
    }

    // Clase base abstracta de las mejoras: guarda el arma envuelta y por defecto le pasa las llamadas
    abstract class Mejora : IArma
    {
        protected IArma Interior { get; }
        protected Mejora(IArma interior) => Interior = interior;

        // virtual: las subclases pueden cambiar solo lo que necesitan
        public virtual int Dano => Interior.Dano;
        public virtual string Descripcion => Interior.Descripcion;
    }

    class Afilada : Mejora
    {
        public Afilada(IArma interior) : base(interior) { }
        public override int Dano => Interior.Dano + 5;
        public override string Descripcion => Interior.Descripcion + " afilada";
    }

    class DeFuego : Mejora
    {
        public DeFuego(IArma interior) : base(interior) { }
        // Con enteros, * 3 / 2 redondea hacia abajo sin pasar por double
        public override int Dano => Interior.Dano * 3 / 2;
        public override string Descripcion => Interior.Descripcion + " de fuego";
    }

    class Doble : Mejora
    {
        public Doble(IArma interior) : base(interior) { }
        public override int Dano => Interior.Dano * 2;
        // Pone "Doble" delante y pasa a minúsculas la descripción del arma envuelta
        public override string Descripcion => "Doble " + Interior.Descripcion.ToLowerInvariant();
    }

    public static void Ejecutar()
    {
        IArma basica = new Espada();
        IArma afiladaYFuego = new DeFuego(new Afilada(basica));
        IArma fuegoYAfilada = new Afilada(new DeFuego(basica));
        IArma completa = new Doble(new DeFuego(new Afilada(new Afilada(basica))));

        foreach (IArma arma in new[] { basica, afiladaYFuego, fuegoYAfilada, completa })
        {
            Console.WriteLine($"  {arma.Descripcion,-38} daño {arma.Dano}");
        }

        MenuEjercicios.Comprobar(basica.Dano == 10, "La espada básica hace 10 de daño");
        MenuEjercicios.Comprobar(afiladaYFuego.Dano == 22, "Afilar y luego encantar: (10 + 5) x 1.5 = 22");
        MenuEjercicios.Comprobar(fuegoYAfilada.Dano == 20, "Encantar y luego afilar: 10 x 1.5 + 5 = 20");
        MenuEjercicios.Comprobar(completa.Dano == 60, "Doble de fuego con dos afilados: (10 + 5 + 5) x 1.5 x 2 = 60");
        MenuEjercicios.Comprobar(completa.Descripcion == "Doble espada afilada afilada de fuego", "La descripción se construye capa a capa");
        MenuEjercicios.Comprobar(basica.Dano == 10, "Envolver un arma no cambia el arma original");
    }
}
