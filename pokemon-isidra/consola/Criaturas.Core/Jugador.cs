using System.Collections.Generic;

namespace Criaturas.Core
{
    // El equipo con el que combates y el PC de la máquina de café (sección 8 del GDD).
    public class Jugador
    {
        public const int MaxEquipo = 4;

        public List<Criatura> Equipo { get; } = new List<Criatura>();
        public List<Criatura> Almacen { get; } = new List<Criatura>();

        // Del equipo al PC; en el equipo tiene que quedar al menos una.
        public bool Depositar(Criatura criatura)
        {
            if (Equipo.Count <= 1 || !Equipo.Remove(criatura)) return false;
            Almacen.Add(criatura);
            return true;
        }

        // Del PC al equipo, si el equipo no está lleno.
        public bool Retirar(Criatura criatura)
        {
            if (Equipo.Count >= MaxEquipo || !Almacen.Remove(criatura)) return false;
            Equipo.Add(criatura);
            return true;
        }
    }
}
