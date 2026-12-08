// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 1. Deshacer y rehacer con Stack<T>.
// Enunciado: un editor de niveles guarda un mapa de 5x5 casillas. Cada vez que se pinta una casilla:
//  - se apila en "deshacer" un cambio con la posición, el valor anterior y el nuevo;
//  - la pila "rehacer" se vacía (un cambio nuevo rompe la línea de rehacer).
// Deshacer saca el último cambio de "deshacer", restaura el valor anterior y lo pasa a "rehacer".
// Rehacer hace lo contrario. Si la pila está vacía, la operación no hace nada y devuelve false.
// Stack<T> es LIFO (el último en entrar es el primero en salir), justo lo que necesita un historial.
// En Java existe la clase Stack, pero se recomienda Deque; en C# Stack<T> es la opción normal.

class Ejercicio1
{
    public const string Titulo = "Stack<T>: deshacer y rehacer en un editor de niveles";

    // Un record struct es un tipo por valor con igualdad y ToString ya escritos
    readonly record struct Cambio(int Fila, int Col, char Anterior, char Nuevo);

    class Editor
    {
        public char[,] Mapa { get; } = new char[5, 5];
        readonly Stack<Cambio> deshacer = new();
        readonly Stack<Cambio> rehacer = new();

        public Editor()
        {
            // GetLength(0) son las filas y GetLength(1) las columnas de una matriz [,]
            for (int f = 0; f < Mapa.GetLength(0); f++)
            {
                for (int c = 0; c < Mapa.GetLength(1); c++)
                {
                    Mapa[f, c] = '.';
                }
            }
        }

        public void Pintar(int fila, int col, char valor)
        {
            if (Mapa[fila, col] == valor)
            {
                return;     // No guardamos cambios que no cambian nada
            }
            deshacer.Push(new Cambio(fila, col, Mapa[fila, col], valor));
            rehacer.Clear();
            Mapa[fila, col] = valor;
        }

        public bool Deshacer()
        {
            // TryPop devuelve false si la pila está vacía, en vez de lanzar una excepción como Pop
            if (!deshacer.TryPop(out Cambio cambio))
            {
                return false;
            }
            Mapa[cambio.Fila, cambio.Col] = cambio.Anterior;
            rehacer.Push(cambio);
            return true;
        }

        public bool Rehacer()
        {
            if (!rehacer.TryPop(out Cambio cambio))
            {
                return false;
            }
            Mapa[cambio.Fila, cambio.Col] = cambio.Nuevo;
            deshacer.Push(cambio);
            return true;
        }

        public string Fila(int f)
        {
            // Enumerable.Range genera 0..4 y Select convierte cada columna en su carácter
            return new string(Enumerable.Range(0, Mapa.GetLength(1)).Select(c => Mapa[f, c]).ToArray());
        }
    }

    public static void Ejecutar()
    {
        var editor = new Editor();
        editor.Pintar(0, 0, '#');
        editor.Pintar(0, 1, '#');
        editor.Pintar(2, 2, 'E');
        Console.WriteLine("Tras pintar tres casillas:");
        for (int f = 0; f < 3; f++)
        {
            Console.WriteLine("  " + editor.Fila(f));
        }

        MenuEjercicios.Comprobar(editor.Fila(0) == "##..." && editor.Mapa[2, 2] == 'E', "Las tres casillas están pintadas");

        editor.Deshacer();
        editor.Deshacer();
        MenuEjercicios.Comprobar(editor.Fila(0) == "#...." && editor.Mapa[2, 2] == '.', "Deshacer dos veces quita los dos últimos cambios");

        editor.Rehacer();
        MenuEjercicios.Comprobar(editor.Fila(0) == "##...", "Rehacer vuelve a poner el último cambio deshecho");

        editor.Pintar(4, 4, 'S');
        MenuEjercicios.Comprobar(!editor.Rehacer(), "Un cambio nuevo vacía la pila de rehacer");

        editor.Deshacer();
        editor.Deshacer();
        editor.Deshacer();
        MenuEjercicios.Comprobar(!editor.Deshacer(), "Con la pila vacía, Deshacer devuelve false");
        MenuEjercicios.Comprobar(Enumerable.Range(0, 5).All(f => editor.Fila(f) == "....."), "Al deshacerlo todo, el mapa vuelve a estar vacío");

        editor.Pintar(1, 1, '.');
        MenuEjercicios.Comprobar(!editor.Deshacer(), "Pintar el mismo valor no se guarda en el historial");
    }
}
