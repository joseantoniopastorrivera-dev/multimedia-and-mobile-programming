// Autor: JAPR
// Fecha: 08/12/2026
// Ejercicio 7. Partida guardada a prueba de trampas: Base64 y SHA-256.
// Enunciado: si la partida se guarda como texto, cualquiera puede abrirla y ponerse 999 999 monedas.
//  - Codificar(texto): pasa el texto a bytes UTF-8 y de ahí a Base64 (ya no se lee a simple vista);
//  - añade una huella SHA-256 de los datos más una "sal" secreta del juego;
//  - Decodificar(guardado): recalcula la huella y, si no coincide, rechaza la partida (devuelve null).
// Base64 no es cifrado: solo cambia la forma de escribir los bytes y cualquiera puede deshacerlo.
// Lo que detecta la trampa es la huella: cambiar un solo carácter cambia el hash por completo.
// La sal está en el código del juego, así que un tramposo decidido podría encontrarla: es una barrera, no seguridad real.

using System.Security.Cryptography;
using System.Text;

class Ejercicio7
{
    public const string Titulo = "Base64 y SHA-256: detectar partidas manipuladas";

    const string Sal = "pmdm-isidra-2026";

    static string Huella(string datos)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(Sal + datos));
        return Convert.ToHexString(hash);   // 32 bytes -> 64 caracteres hexadecimales
    }

    static string Codificar(string datos)
    {
        string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(datos));
        return $"{base64}.{Huella(datos)}";
    }

    static string? Decodificar(string guardado)
    {
        string[] partes = guardado.Split('.');
        if (partes.Length != 2)
        {
            return null;
        }
        string datos;
        try
        {
            datos = Encoding.UTF8.GetString(Convert.FromBase64String(partes[0]));
        }
        catch (FormatException)
        {
            return null;    // No es Base64 válido
        }
        // FixedTimeEquals tarda lo mismo acierte o falle: no da pistas de cuántos caracteres coinciden
        bool valida = CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Huella(datos)), Encoding.ASCII.GetBytes(partes[1]));
        return valida ? datos : null;
    }

    public static void Ejecutar()
    {
        string partida = "jugador=Ana;monedas=150;nivel=4";
        string guardado = Codificar(partida);
        Console.WriteLine($"Guardado: {guardado[..40]}...");

        MenuEjercicios.Comprobar(!guardado.Contains("monedas"), "En el fichero no se lee «monedas» a simple vista");
        MenuEjercicios.Comprobar(Decodificar(guardado) == partida, "Una partida sin tocar se carga igual");
        MenuEjercicios.Comprobar(Huella(partida).Length == 64, "La huella SHA-256 tiene 64 caracteres hexadecimales");

        // El tramposo decodifica el Base64, cambia las monedas y lo vuelve a codificar, pero no sabe la sal
        string trampa = partida.Replace("150", "999999");
        string falso = Convert.ToBase64String(Encoding.UTF8.GetBytes(trampa)) + "." + guardado.Split('.')[1];
        MenuEjercicios.Comprobar(Decodificar(falso) == null, "Cambiar las monedas sin rehacer la huella se detecta");

        // Rehacer la huella sin la sal tampoco sirve
        string sinSal = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(trampa)));
        string falso2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(trampa)) + "." + sinSal;
        MenuEjercicios.Comprobar(Decodificar(falso2) == null, "Una huella calculada sin la sal se rechaza");

        // Cambiar una sola letra cambia casi todos los caracteres de la huella (efecto avalancha)
        string h1 = Huella(partida);
        string h2 = Huella(partida.Replace("Ana", "Ane"));
        int distintos = h1.Zip(h2).Count(par => par.First != par.Second);
        Console.WriteLine($"Cambiando una letra cambian {distintos} de 64 caracteres de la huella");
        MenuEjercicios.Comprobar(distintos > 40, "Una letra distinta cambia más de 40 de los 64 caracteres");

        MenuEjercicios.Comprobar(Decodificar("esto no es base64!.ABC") == null && Decodificar("sin punto") == null, "Un fichero corrupto se rechaza sin excepciones");
    }
}
