// Ejercicio 37. Calculadora en notación polaca inversa.
// Enunciado: evalúa una expresión en la que cada operador va después de sus operandos, separados por espacios.
// Los números se apilan; un operador saca los dos últimos (el segundo es el de la derecha) y apila el resultado.
// Al final debe quedar un único valor en la pila.
public static class Ejercicio37
{
    public const string Titulo = "Calculadora en notación polaca inversa";

    public static double EvaluarRpn(string expresion)
    {
        var pila = new Stack<double>();
        foreach (string token in expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (double.TryParse(token, System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out double numero))
            {
                pila.Push(numero);
                continue;
            }

            if (pila.Count < 2) throw new InvalidOperationException("Faltan operandos.");
            double b = pila.Pop(), a = pila.Pop();
            pila.Push(token switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => a / b,
                _ => throw new InvalidOperationException($"Operador no válido: {token}")
            });
        }

        if (pila.Count != 1) throw new InvalidOperationException("Expresión incompleta.");
        return pila.Pop();
    }

    public static bool Comprobar() =>
        EvaluarRpn("3 4 + 2 *") == 14 && EvaluarRpn("10 2 8 * + 3 -") == 23;
}
