// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 5. Eventos.
// Enunciado: crea un Termostato con una propiedad Temperatura y dos eventos:
//  - TemperaturaCambiada (EventHandler<TemperaturaEventArgs>), que avisa con la temperatura anterior y
//    la nueva solo cuando el valor cambia de verdad;
//  - AlarmaCalor (Action<double>), que avisa cuando se superan los 30 grados.
// Suscríbete con +=, comprueba los avisos, date de baja con -= y comprueba que ya no llegan.
// Es el patrón observador: en Java se programa a mano con una lista de listeners;
// en C# viene en el lenguaje, y Unity lo usa en sus UnityEvent y en los botones.

class Ejercicio5
{
    public const string Titulo = "Eventos: termostato con suscriptores += y -=";

    // Datos que viajan con el aviso. Por convención heredan de EventArgs
    class TemperaturaEventArgs : EventArgs
    {
        public double Anterior { get; }
        public double Actual { get; }

        public TemperaturaEventArgs(double anterior, double actual)
        {
            Anterior = anterior;
            Actual = actual;
        }
    }

    class Termostato
    {
        // event: desde fuera solo se puede hacer += y -=, nunca lanzarlo ni borrarlo
        public event EventHandler<TemperaturaEventArgs>? TemperaturaCambiada;
        public event Action<double>? AlarmaCalor;

        private double temperatura;
        public double Temperatura
        {
            get => temperatura;
            set
            {
                if (value == temperatura)
                {
                    return; // Sin cambio, sin aviso
                }
                double anterior = temperatura;
                temperatura = value;
                // ?. solo lo lanza si hay algún suscriptor (si no, el evento vale null)
                TemperaturaCambiada?.Invoke(this, new TemperaturaEventArgs(anterior, value));
                if (value > 30)
                {
                    AlarmaCalor?.Invoke(value);
                }
            }
        }
    }

    public static void Ejecutar()
    {
        var termostato = new Termostato { Temperatura = 20 };
        var registro = new List<string>();
        int alarmas = 0;

        // Guardamos la lambda en una variable para poder darla de baja después con -=
        EventHandler<TemperaturaEventArgs> anotar = (emisor, e) =>
        {
            registro.Add($"{e.Anterior} -> {e.Actual}");
            Console.WriteLine($"  Aviso: {e.Anterior} -> {e.Actual} grados");
        };
        termostato.TemperaturaCambiada += anotar;
        termostato.AlarmaCalor += t => alarmas++;

        termostato.Temperatura = 25;
        termostato.Temperatura = 25;   // Mismo valor: no avisa
        termostato.Temperatura = 32;

        MenuEjercicios.Comprobar(registro.SequenceEqual(new[] { "20 -> 25", "25 -> 32" }), "Avisa solo cuando la temperatura cambia");
        MenuEjercicios.Comprobar(alarmas == 1, "La alarma salta una vez, al pasar de 30 grados");

        termostato.TemperaturaCambiada -= anotar;
        termostato.Temperatura = 18;
        MenuEjercicios.Comprobar(registro.Count == 2, "Después de -= el suscriptor ya no recibe avisos");

        // Esta línea no compila fuera de la clase, y esa es la diferencia entre event y un delegado normal:
        // termostato.TemperaturaCambiada = null;
    }
}
