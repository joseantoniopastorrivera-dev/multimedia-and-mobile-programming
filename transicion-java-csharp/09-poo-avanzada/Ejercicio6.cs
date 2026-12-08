// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 6. Interfaces: métodos por defecto e implementación explícita.
// Enunciado: los objetos de un juego pueden ser IDanable (reciben daño) o IInteractuable (el jugador los usa).
//  - IDanable trae un método por defecto, EstaDestruido(), que ya funciona sin que la clase lo escriba;
//  - un Barril es IDanable e IInteractuable, y las dos interfaces tienen un método Descripcion():
//    el Barril los implementa de forma explícita (IDanable.Descripcion()), uno por interfaz;
//  - un método explícito solo se puede llamar a través de una variable del tipo de la interfaz.
// Los métodos por defecto (C# 8) son como los default de Java 8: permiten añadir métodos a una interfaz
// sin romper las clases que ya la implementaban. Ojo: solo se ven a través de la interfaz.

class Ejercicio6
{
    public const string Titulo = "Interfaces: métodos por defecto e implementación explícita";

    interface IDanable
    {
        int Vida { get; }
        void RecibirDano(int dano);
        string Descripcion();

        // Método por defecto: tiene cuerpo dentro de la interfaz
        bool EstaDestruido() => Vida <= 0;
    }

    interface IInteractuable
    {
        string Descripcion();
        string Usar();
    }

    class Barril : IDanable, IInteractuable
    {
        public int Vida { get; private set; } = 20;
        public bool Abierto { get; private set; }

        public void RecibirDano(int dano) => Vida = Math.Max(0, Vida - dano);

        // Implementación explícita: el nombre lleva delante la interfaz y no lleva public
        string IDanable.Descripcion() => $"Barril con {Vida} de vida";
        string IInteractuable.Descripcion() => Abierto ? "Barril abierto" : "Barril cerrado: pulsa E para abrir";

        public string Usar()
        {
            Abierto = true;
            return "Encuentras 3 flechas";
        }
    }

    class Muro : IDanable
    {
        public int Vida { get; private set; } = 100;
        public void RecibirDano(int dano) => Vida -= dano / 2;     // Los muros reciben la mitad
        public string Descripcion() => $"Muro con {Vida} de vida";

        // Sustituye al método por defecto: un muro nunca se destruye del todo
        public bool EstaDestruido() => false;
    }

    public static void Ejecutar()
    {
        var barril = new Barril();
        // barril.Descripcion() no compilaría: es explícita. Hay que mirarlo "como" una de sus interfaces
        IDanable danable = barril;
        IInteractuable interactuable = barril;

        Console.WriteLine($"  Como IDanable: {danable.Descripcion()}");
        Console.WriteLine($"  Como IInteractuable: {interactuable.Descripcion()}");
        MenuEjercicios.Comprobar(danable.Descripcion() == "Barril con 20 de vida", "Vista como IDanable, la descripción habla de la vida");
        MenuEjercicios.Comprobar(interactuable.Descripcion().StartsWith("Barril cerrado"), "Vista como IInteractuable, explica cómo usarlo");

        interactuable.Usar();
        MenuEjercicios.Comprobar(interactuable.Descripcion() == "Barril abierto", "Tras usarlo cambia su descripción de interacción");

        MenuEjercicios.Comprobar(!danable.EstaDestruido(), "El método por defecto funciona sin escribirlo en Barril");
        danable.RecibirDano(25);
        MenuEjercicios.Comprobar(danable.EstaDestruido() && barril.Vida == 0, "Con 25 de daño el barril queda destruido");

        // Una lista de IDanable mezcla barriles y muros: cada uno responde según su clase
        var objetos = new List<IDanable> { new Barril(), new Muro() };
        foreach (IDanable o in objetos)
        {
            o.RecibirDano(500);
        }
        MenuEjercicios.Comprobar(objetos[0].EstaDestruido() && !objetos[1].EstaDestruido(), "El muro sustituye el método por defecto y nunca se destruye");

        // "is" comprueba si un objeto implementa una interfaz (o es de una clase) sin lanzar excepciones
        int usables = objetos.Count(o => o is IInteractuable);
        MenuEjercicios.Comprobar(usables == 1, "Solo uno de los dos objetos se puede usar (is IInteractuable)");
    }
}
