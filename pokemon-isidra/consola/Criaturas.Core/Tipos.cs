namespace Criaturas.Core
{
    public enum Tipo
    {
        Normal,
        Fuego,
        Agua,
        Planta
    }

    public static class TablaTipos
    {
        // Triángulo: Fuego > Planta > Agua > Fuego. Normal es neutro.
        public static double Efectividad(Tipo ataque, Tipo defensor)
        {
            if (ataque == Tipo.Normal || defensor == Tipo.Normal) return 1.0;
            if (ataque == defensor) return 0.5;
            if (Gana(ataque) == defensor) return 2.0;
            return 0.5;
        }

        // A qué tipo vence cada tipo elemental.
        private static Tipo Gana(Tipo tipo)
        {
            switch (tipo)
            {
                case Tipo.Fuego: return Tipo.Planta;
                case Tipo.Planta: return Tipo.Agua;
                case Tipo.Agua: return Tipo.Fuego;
                default: return Tipo.Normal;
            }
        }
    }
}
