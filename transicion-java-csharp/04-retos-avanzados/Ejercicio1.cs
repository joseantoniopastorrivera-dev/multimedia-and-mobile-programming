// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 1. Propiedades en lugar de getters y setters.
// Enunciado: crea una clase CuentaBancaria con:
//  - un Titular obligatorio que solo se asigna al crear la cuenta (required e init);
//  - un Saldo que se lee desde fuera pero solo cambia dentro de la clase (private set);
//  - un Limite de descubierto que valida en su set que no sea negativo;
//  - una propiedad calculada Disponible = Saldo + Limite, sin campo propio;
//  - los métodos Ingresar y Retirar, que lanzan una excepción si la operación no es válida.
// En Java harían falta getTitular(), getSaldo() o setLimite(); en C# se usan como si fueran atributos.

class Ejercicio1
{
    public const string Titulo = "Propiedades: cuenta bancaria con init, private set y validación";

    class CuentaBancaria
    {
        // required obliga a darle valor al crear el objeto; init impide cambiarlo después
        public required string Titular { get; init; }

        // Propiedad automática: el compilador crea el campo oculto. El set solo se usa dentro de la clase
        public decimal Saldo { get; private set; }

        // Propiedad con campo propio, porque el set tiene que validar
        private decimal limite;
        public decimal Limite
        {
            get => limite;
            set
            {
                // value es el valor que se intenta asignar
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "El límite no puede ser negativo");
                }
                // Con saldo -50 y límite 20, Disponible saldría negativo: el descubierto ya pasa del límite
                if (value < -Saldo)
                {
                    throw new InvalidOperationException($"El descubierto actual ({-Saldo} €) supera ese límite");
                }
                limite = value;
            }
        }

        // Propiedad calculada con =>: no guarda nada, se calcula cada vez que se lee
        public decimal Disponible => Saldo + Limite;

        public void Ingresar(decimal cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser positiva", nameof(cantidad));
            }
            Saldo += cantidad;
        }

        public void Retirar(decimal cantidad)
        {
            if (cantidad <= 0 || cantidad > Disponible)
            {
                throw new InvalidOperationException($"No se pueden retirar {cantidad} €");
            }
            Saldo -= cantidad;
        }
    }

    public static void Ejecutar()
    {
        // Inicializador de objeto: asigna propiedades sin necesitar un constructor con parámetros.
        // decimal (sufijo m) se usa para dinero porque no tiene errores de redondeo en base 10
        var cuenta = new CuentaBancaria { Titular = "Ana", Limite = 100m };
        cuenta.Ingresar(250m);
        cuenta.Retirar(300m);
        Console.WriteLine($"{cuenta.Titular}: saldo {cuenta.Saldo} €, disponible {cuenta.Disponible} €");

        MenuEjercicios.Comprobar(cuenta.Saldo == -50m, "El saldo queda en -50 tras ingresar 250 y retirar 300");
        MenuEjercicios.Comprobar(cuenta.Disponible == 50m, "Disponible = saldo + límite = 50");

        bool rechazado = false;
        try
        {
            cuenta.Retirar(60m);
        }
        catch (InvalidOperationException)
        {
            rechazado = true;
        }
        MenuEjercicios.Comprobar(rechazado && cuenta.Saldo == -50m, "Retirar más de lo disponible lanza excepción y no toca el saldo");

        rechazado = false;
        try
        {
            cuenta.Limite = -1m;
        }
        catch (ArgumentOutOfRangeException)
        {
            rechazado = true;
        }
        MenuEjercicios.Comprobar(rechazado && cuenta.Limite == 100m, "El set rechaza un límite negativo");

        rechazado = false;
        try
        {
            cuenta.Limite = 20m; // El saldo es -50: el descubierto ya supera 20
        }
        catch (InvalidOperationException)
        {
            rechazado = true;
        }
        MenuEjercicios.Comprobar(rechazado && cuenta.Limite == 100m, "El set rechaza un límite menor que el descubierto actual");

        // Estas dos líneas no compilan, y ese es el objetivo de init y private set:
        // cuenta.Titular = "Luis";   // init: solo al crear el objeto
        // cuenta.Saldo = 1000m;      // el set es privado
    }
}
