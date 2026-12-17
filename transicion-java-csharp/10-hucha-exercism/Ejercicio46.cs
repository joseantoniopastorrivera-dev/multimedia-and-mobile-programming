// Ejercicio 46. Raíz por bisección.
// Enunciado: aproxima una raíz de f en [a, b], donde f(a) y f(b) tienen signos opuestos.
// En cada paso se conserva la mitad del intervalo que sigue cambiando de signo, hasta que la anchura sea menor que la tolerancia.
public static class Ejercicio46
{
    public const string Titulo = "Raíz por bisección";

    public static double RaizPorBiseccion(Func<double, double> f, double a, double b, double tolerancia = 1e-9)
    {
        if (f(a) * f(b) > 0)
            throw new ArgumentException("f(a) y f(b) deben tener signos opuestos.");

        while (b - a > tolerancia)
        {
            double medio = (a + b) / 2;
            if (f(a) * f(medio) <= 0) b = medio;
            else a = medio;
        }
        return (a + b) / 2;
    }

    public static bool Comprobar() =>
        Math.Abs(RaizPorBiseccion(x => x * x - 2, 0, 2) - Math.Sqrt(2)) < 1e-6
        && Math.Abs(RaizPorBiseccion(x => x - 1, 0, 3) - 1) < 1e-6;
}
