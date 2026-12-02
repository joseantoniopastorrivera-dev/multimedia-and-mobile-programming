using System;

namespace Criaturas.Core
{
    // Fórmulas de la sección 7 del GDD. Todo el azar sale del Random que se pasa.
    public static class Formulas
    {
        public static int CalcularDano(Criatura atacante, Ataque ataque, Criatura defensor, Random azar)
        {
            double danoBase = ataque.Potencia * (double)atacante.Ataque / defensor.Defensa / 5 + 1;
            double efectividad = TablaTipos.Efectividad(ataque.Tipo, defensor.Tipo);
            double variacion = 0.85 + 0.15 * azar.NextDouble();
            return Math.Max(1, (int)(danoBase * efectividad * variacion));
        }

        public static double ProbabilidadCaptura(Criatura salvaje)
        {
            double vidaPerdida = 1.0 - (double)salvaje.Vida / salvaje.VidaMax;
            return 0.15 + 0.75 * vidaPerdida;
        }
    }
}
