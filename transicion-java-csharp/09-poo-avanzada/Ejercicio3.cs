// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 3. Indexadores: un tablero de ajedrez que se usa como un array.
// Enunciado: crea una clase Tablero de 8x8 que guarde una pieza (char) por casilla, con dos indexadores:
//  - this[int fila, int col]: acceso numérico, de 0 a 7, con comprobación de límites;
//  - this[string casilla]: acceso con la notación del ajedrez ("e4"), que se traduce al numérico;
//  - '.' significa casilla vacía. Mover(desde, hasta) mueve una pieza y devuelve la que se ha comido.
// Un indexador es una propiedad con parámetros: permite escribir tablero["e2"] en lugar de
// tablero.GetPieza("e2"). Java no tiene indexadores; List<T> y Dictionary de C# los usan por dentro.

class Ejercicio3
{
    public const string Titulo = "Indexadores: un tablero con notación de ajedrez";

    class Tablero
    {
        readonly char[,] casillas = new char[8, 8];

        public Tablero()
        {
            for (int f = 0; f < 8; f++)
            {
                for (int c = 0; c < 8; c++)
                {
                    casillas[f, c] = '.';
                }
            }
            // Fila 0 = fila 1 del ajedrez (blancas, en mayúscula); fila 7 = fila 8 (negras, en minúscula)
            const string Fondo = "TCADRACT";
            for (int c = 0; c < 8; c++)
            {
                casillas[0, c] = Fondo[c];
                casillas[1, c] = 'P';
                casillas[6, c] = 'p';
                casillas[7, c] = char.ToLowerInvariant(Fondo[c]);
            }
        }

        public char this[int fila, int col]
        {
            get
            {
                Validar(fila, col);
                return casillas[fila, col];
            }
            set
            {
                Validar(fila, col);
                casillas[fila, col] = value;    // value es lo que hay a la derecha del =
            }
        }

        // Segundo indexador, sobrecargado con otro tipo de parámetro. Reutiliza el primero
        public char this[string casilla]
        {
            get => this[Fila(casilla), Columna(casilla)];
            set => this[Fila(casilla), Columna(casilla)] = value;
        }

        public char Mover(string desde, string hasta)
        {
            char pieza = this[desde];
            if (pieza == '.')
            {
                throw new InvalidOperationException($"No hay ninguna pieza en {desde}");
            }
            char comida = this[hasta];
            this[hasta] = pieza;
            this[desde] = '.';
            return comida;
        }

        // "e4": la letra es la columna (a = 0) y el número la fila (1 = 0)
        static int Columna(string casilla) => casilla.Length == 2 ? casilla[0] - 'a' : -1;
        static int Fila(string casilla) => casilla.Length == 2 ? casilla[1] - '1' : -1;

        static void Validar(int fila, int col)
        {
            if (fila is < 0 or > 7 || col is < 0 or > 7)    // Patrones relacionales con "or"
            {
                throw new ArgumentOutOfRangeException(nameof(fila), $"Casilla fuera del tablero: ({fila}, {col})");
            }
        }

        public void Dibujar()
        {
            for (int f = 7; f >= 0; f--)    // La fila 8 arriba, como se mira un tablero
            {
                Console.Write($"  {f + 1} ");
                for (int c = 0; c < 8; c++)
                {
                    Console.Write(casillas[f, c]);
                }
                Console.WriteLine();
            }
            Console.WriteLine("    abcdefgh");
        }
    }

    public static void Ejecutar()
    {
        var tablero = new Tablero();
        MenuEjercicios.Comprobar(tablero["e1"] == 'R' && tablero[0, 4] == 'R', "e1 y [0, 4] son la misma casilla: el rey blanco");
        MenuEjercicios.Comprobar(tablero["d8"] == 'd', "En d8 está la dama negra");

        tablero.Mover("e2", "e4");
        tablero.Mover("d7", "d5");
        char comida = tablero.Mover("e4", "d5");
        tablero.Dibujar();

        MenuEjercicios.Comprobar(comida == 'p', "El peón blanco se come un peón negro en d5");
        MenuEjercicios.Comprobar(tablero["d5"] == 'P' && tablero["e4"] == '.' && tablero["e2"] == '.', "Las casillas quedan actualizadas");

        tablero["h3"] = 'C';    // El set del indexador permite colocar piezas directamente
        MenuEjercicios.Comprobar(tablero[2, 7] == 'C', "Colocar con [\"h3\"] y leer con [2, 7] es lo mismo");

        bool fuera = false;
        try
        {
            _ = tablero["z9"];
        }
        catch (ArgumentOutOfRangeException)
        {
            fuera = true;
        }
        MenuEjercicios.Comprobar(fuera, "Una casilla fuera del tablero lanza ArgumentOutOfRangeException");

        bool vacia = false;
        try
        {
            tablero.Mover("e5", "e6");
        }
        catch (InvalidOperationException)
        {
            vacia = true;
        }
        MenuEjercicios.Comprobar(vacia, "Mover desde una casilla vacía lanza InvalidOperationException");
    }
}
