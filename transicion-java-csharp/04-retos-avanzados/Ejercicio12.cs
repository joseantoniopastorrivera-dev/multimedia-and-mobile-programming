// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 12. Excepciones propias, using e IDisposable.
// Enunciado:
//  - crea una excepción SaldoInsuficienteException con una propiedad Falta;
//  - crea una clase Conexion que implemente IDisposable y anote en un registro cuándo se abre, cuándo
//    envía y cuándo se cierra;
//  - demuestra que using cierra la conexión al salir del bloque, también si salta una excepción;
//  - usa un filtro de excepción (catch ... when) y un bloque finally;
//  - comprueba que usar la conexión después de cerrarla lanza ObjectDisposedException.
// Diferencias con Java: no hay excepciones comprobadas (ni throws), using equivale a
// try-with-resources e IDisposable a AutoCloseable.

class Ejercicio12
{
    public const string Titulo = "Excepciones propias, using e IDisposable";

    class SaldoInsuficienteException : Exception
    {
        public decimal Falta { get; }

        // : base(...) llama al constructor de Exception, como super(...) en Java
        public SaldoInsuficienteException(decimal falta) : base($"Faltan {falta} €")
        {
            Falta = falta;
        }
    }

    class Conexion : IDisposable
    {
        private readonly string nombre;
        private readonly List<string> registro;
        private bool cerrada;

        public Conexion(string nombre, List<string> registro)
        {
            this.nombre = nombre;
            this.registro = registro;
            registro.Add($"abrir {nombre}");
        }

        public void Enviar(string mensaje)
        {
            // ObjectDisposedException.ThrowIf lanza la excepción si la condición es cierta
            ObjectDisposedException.ThrowIf(cerrada, this);
            if (mensaje.Length == 0)
            {
                throw new ArgumentException("El mensaje está vacío", nameof(mensaje));
            }
            registro.Add($"enviar {mensaje}");
        }

        // Dispose debe poder llamarse varias veces sin fallar
        public void Dispose()
        {
            if (!cerrada)
            {
                cerrada = true;
                registro.Add($"cerrar {nombre}");
            }
        }
    }

    static void Cobrar(decimal saldo, decimal importe)
    {
        if (importe > saldo)
        {
            throw new SaldoInsuficienteException(importe - saldo);
        }
    }

    // using sin llaves: la conexión se cierra al terminar el método, pase lo que pase
    static void EnviarVacio(List<string> registro)
    {
        using var conexion = new Conexion("B", registro);
        conexion.Enviar("");
    }

    public static void Ejecutar()
    {
        var registro = new List<string>();

        // 1. using con bloque: Dispose se llama al cerrar la llave
        Conexion guardada;
        using (var conexion = new Conexion("A", registro))
        {
            conexion.Enviar("hola");
            guardada = conexion;
        }
        Console.WriteLine(string.Join(" | ", registro));
        MenuEjercicios.Comprobar(registro.SequenceEqual(new[] { "abrir A", "enviar hola", "cerrar A" }), "using cierra la conexión al salir del bloque");

        bool cerradaLanza = false;
        try
        {
            guardada.Enviar("otra vez");
        }
        catch (ObjectDisposedException)
        {
            cerradaLanza = true;
        }
        MenuEjercicios.Comprobar(cerradaLanza, "Usarla después de cerrarla lanza ObjectDisposedException");

        // 2. Con excepción: Dispose se ejecuta antes de llegar al catch. El filtro when elige el catch
        registro.Clear();
        try
        {
            EnviarVacio(registro);
        }
        catch (ArgumentException e) when (e.ParamName == "mensaje")
        {
            registro.Add("capturada");
        }
        MenuEjercicios.Comprobar(registro.SequenceEqual(new[] { "abrir B", "cerrar B", "capturada" }), "La conexión se cierra aunque salte una excepción");

        // 3. Excepción propia con datos y finally
        decimal falta = 0;
        bool finallyEjecutado = false;
        try
        {
            Cobrar(50m, 80m);
        }
        catch (SaldoInsuficienteException e)
        {
            falta = e.Falta;
            Console.WriteLine("Capturada: " + e.Message);
        }
        finally
        {
            finallyEjecutado = true;
        }
        MenuEjercicios.Comprobar(falta == 30m && finallyEjecutado, "La excepción propia lleva el dato Falta y finally se ejecuta siempre");

        // Para relanzar dentro de un catch se usa "throw;" y no "throw e;", que perdería la traza original
    }
}
