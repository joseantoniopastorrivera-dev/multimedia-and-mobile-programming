using System.Text;
using Criaturas.Consola;

Console.OutputEncoding = Encoding.UTF8;

// Semilla opcional: "dotnet run -- 42" repite siempre la misma partida.
int semilla = args.Length > 0 ? int.Parse(args[0]) : Environment.TickCount;
new Juego(new Random(semilla)).Jugar();
