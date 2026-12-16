// Ejercicio 24. Paréntesis balanceados.
// Enunciado: comprueba que cada signo de apertura ((, [, {) tiene su cierre en el orden correcto.
// Una pila guarda los signos abiertos: cada cierre debe coincidir con el último que se abrió.
public static class Ejercicio24
{
    public const string Titulo = "Paréntesis balanceados";

    public static bool EstaBalanceado(string texto)
    {
        var pila = new Stack<char>();
        foreach (char c in texto)
        {
            switch (c)
            {
                case '(' or '[' or '{':
                    pila.Push(c);
                    break;
                case ')' or ']' or '}':
                    if (pila.Count == 0 || CierreDe(pila.Pop()) != c) return false;
                    break;
            }
        }
        return pila.Count == 0;
    }

    private static char CierreDe(char apertura) => apertura switch
    {
        '(' => ')',
        '[' => ']',
        _ => '}'
    };

    public static bool Comprobar() =>
        EstaBalanceado("{[()]}") && !EstaBalanceado("([)]") && !EstaBalanceado("(")
        && EstaBalanceado("texto sin signos");
}
