// Autor: JAPR
// Fecha: 03/12/2026
// Ejercicio 17. async y await.
// Enunciado: simula la descarga de tres recursos (Task.Delay hace de espera de red) y comprueba:
//  - que esperarlos uno detrás de otro tarda la suma de los tiempos;
//  - que lanzarlos a la vez y esperar con Task.WhenAll tarda solo lo que el más lento;
//  - que Task.WhenAny permite poner un tiempo límite;
//  - que un CancellationToken cancela una espera larga;
//  - que una excepción dentro de un método async llega a quien hace await.
// En Java se usaría CompletableFuture; en Unity, async/await o corrutinas para no congelar el juego.

using System.Diagnostics;

class Ejercicio17
{
    public const string Titulo = "async y await: secuencial, en paralelo, tiempo límite y cancelación";

    // async Task<int>: el método devuelve una tarea que, al terminar, tendrá un int
    static async Task<int> DescargarAsync(string recurso, int milisegundos, List<string> registro)
    {
        // lock: las tareas pueden terminar a la vez en hilos distintos y List no admite escrituras simultáneas
        lock (registro)
        {
            registro.Add($"empieza {recurso}");
        }
        await Task.Delay(milisegundos);   // Espera sin bloquear el hilo
        lock (registro)
        {
            registro.Add($"termina {recurso}");
        }
        return recurso.Length;
    }

    static async Task FallarAsync()
    {
        await Task.Delay(10);
        throw new InvalidOperationException("Servidor caído");
    }

    static async Task EjecutarAsync()
    {
        var registro = new List<string>();
        var reloj = Stopwatch.StartNew();

        // 1. Secuencial: cada await espera a que termine antes de lanzar la siguiente
        int total = 0;
        total += await DescargarAsync("mapa", 100, registro);
        total += await DescargarAsync("sonidos", 150, registro);
        total += await DescargarAsync("texturas", 200, registro);
        long secuencial = reloj.ElapsedMilliseconds;
        Console.WriteLine($"Secuencial: {secuencial} ms");
        // Márgenes amplios: el reloj del sistema y la carga del ordenador mueven unos milisegundos los tiempos
        MenuEjercicios.Comprobar(secuencial >= 400 && total == 4 + 7 + 8, "En secuencia tarda casi la suma de 100 + 150 + 200 ms");

        // 2. En paralelo: se lanzan las tres tareas y después se espera a todas
        registro.Clear();
        reloj.Restart();
        Task<int>[] tareas =
        {
            DescargarAsync("mapa", 100, registro),
            DescargarAsync("sonidos", 150, registro),
            DescargarAsync("texturas", 200, registro),
        };
        int[] resultados = await Task.WhenAll(tareas);
        long paralelo = reloj.ElapsedMilliseconds;
        Console.WriteLine($"En paralelo: {paralelo} ms");
        MenuEjercicios.Comprobar(paralelo < secuencial * 0.8 && resultados.Sum() == 19, "En paralelo tarda mucho menos que en secuencia");
        MenuEjercicios.Comprobar(registro.Take(3).All(r => r.StartsWith("empieza")), "Las tres descargas empiezan antes de que termine ninguna");

        // 3. Tiempo límite: WhenAny devuelve la primera tarea que acaba
        Task<int> lenta = DescargarAsync("vídeo", 1000, new List<string>());
        Task primera = await Task.WhenAny(lenta, Task.Delay(50));
        MenuEjercicios.Comprobar(primera != lenta, "WhenAny detecta que la descarga lenta pasa del límite de 50 ms");

        // 4. Cancelación: el token se cancela solo a los 50 ms
        using var cancelacion = new CancellationTokenSource(50);
        bool cancelada = false;
        try
        {
            await Task.Delay(5000, cancelacion.Token);
        }
        catch (OperationCanceledException)
        {
            cancelada = true;
        }
        MenuEjercicios.Comprobar(cancelada, "El CancellationToken corta la espera de 5 segundos");

        // 5. Excepciones: await relanza la excepción de la tarea
        string mensaje = "";
        try
        {
            await FallarAsync();
        }
        catch (InvalidOperationException e)
        {
            mensaje = e.Message;
        }
        MenuEjercicios.Comprobar(mensaje == "Servidor caído", "La excepción del método async llega al await");
    }

    // El menú no es async, así que aquí esperamos a que termine todo.
    // En un programa async desde Main se escribiría: static async Task Main()
    public static void Ejecutar() => EjecutarAsync().GetAwaiter().GetResult();
}
