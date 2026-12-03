// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 16. Máquina de estados de un enemigo.
// Enunciado: programa la inteligencia de un enemigo con un enum de estados (Patrullar, Perseguir,
// Atacar, Huir) y estas reglas, que se comprueban en cada fotograma:
//  - con menos de 25 de vida, huye siempre;
//  - si el jugador está a 1,5 o menos, ataca; a 8 o menos, persigue; a más de 12, patrulla;
//  - entre 8 y 12 mantiene el estado que tenía (histéresis: así no cambia de estado a cada paso
//    cuando el jugador está justo en el límite).
// Guarda un historial con cada cambio de estado y la acción de cada estado con una expresión switch.

class Ejercicio16
{
    public const string Titulo = "Máquina de estados de un enemigo con enum y switch";

    enum Estado
    {
        Patrullar,
        Perseguir,
        Atacar,
        Huir,
    }

    class Enemigo
    {
        public Estado Estado { get; private set; } = Estado.Patrullar;
        public int Vida { get; set; } = 100;
        public List<string> Historial { get; } = new();

        // Decide el siguiente estado. Las reglas van en orden de prioridad: la vida manda sobre la distancia
        private Estado Decidir(float distancia)
        {
            if (Vida < 25)
            {
                return Estado.Huir;
            }
            return distancia switch
            {
                <= 1.5f => Estado.Atacar,
                <= 8f => Estado.Perseguir,
                > 12f => Estado.Patrullar,
                _ => Estado,        // Entre 8 y 12: se queda como está
            };
        }

        // Lo que hace en cada estado
        public string Accion => Estado switch
        {
            Estado.Patrullar => "camina entre sus puntos de ruta",
            Estado.Perseguir => "corre hacia el jugador",
            Estado.Atacar => "golpea",
            Estado.Huir => "se aleja para curarse",
            _ => throw new InvalidOperationException(),
        };

        public void Actualizar(float distanciaJugador)
        {
            Estado nuevo = Decidir(distanciaJugador);
            if (nuevo != Estado)
            {
                Historial.Add($"{Estado} -> {nuevo}");
                Estado = nuevo;
            }
        }
    }

    public static void Ejecutar()
    {
        var enemigo = new Enemigo();
        // Distancia al jugador en cada fotograma; en el sexto el enemigo recibe un golpe fuerte
        float[] distancias = { 20, 7, 10, 1, 5, 5, 30 };
        for (int i = 0; i < distancias.Length; i++)
        {
            if (i == 5)
            {
                enemigo.Vida = 20;
            }
            enemigo.Actualizar(distancias[i]);
            Console.WriteLine($"  distancia {distancias[i],4}: {enemigo.Estado,-9} ({enemigo.Accion})");
        }

        string[] esperado = { "Patrullar -> Perseguir", "Perseguir -> Atacar", "Atacar -> Perseguir", "Perseguir -> Huir" };
        MenuEjercicios.Comprobar(enemigo.Historial.SequenceEqual(esperado), "Historial de cambios de estado");
        MenuEjercicios.Comprobar(enemigo.Historial[1] == "Perseguir -> Atacar", "A distancia 10 no vuelve a patrullar: mantiene Perseguir");
        MenuEjercicios.Comprobar(enemigo.Estado == Estado.Huir, "Con poca vida sigue huyendo aunque el jugador esté lejos");

        var otro = new Enemigo();
        otro.Actualizar(12f);
        MenuEjercicios.Comprobar(otro.Estado == Estado.Patrullar && otro.Historial.Count == 0, "A distancia 12 justa no cambia de estado");
    }
}
