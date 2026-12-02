namespace Criaturas.Core
{
    // Datos del juego (sección 5 y 6 del GDD).
    public static class Catalogo
    {
        public static readonly Ataque Embestida = new Ataque("Embestida", Tipo.Normal, 35);
        public static readonly Ataque Zarpazo = new Ataque("Zarpazo", Tipo.Normal, 40);
        public static readonly Ataque Tizon = new Ataque("Tizón", Tipo.Fuego, 40);
        public static readonly Ataque Salpicon = new Ataque("Salpicón", Tipo.Agua, 40);
        public static readonly Ataque Hojarasca = new Ataque("Hojarasca", Tipo.Planta, 40);

        public static readonly Especie Ascuin = new Especie("Ascuín", Tipo.Fuego, 20, 12, 8, 12, Embestida, Tizon);
        public static readonly Especie Gotin = new Especie("Gotín", Tipo.Agua, 22, 10, 10, 10, Embestida, Salpicon);
        public static readonly Especie Brotel = new Especie("Brotel", Tipo.Planta, 24, 10, 11, 8, Embestida, Hojarasca);
        public static readonly Especie Pelusin = new Especie("Pelusín", Tipo.Normal, 18, 9, 8, 14, Embestida, Zarpazo);
        public static readonly Especie Llamaron = new Especie("Llamarón", Tipo.Fuego, 26, 14, 10, 11, Zarpazo, Tizon);
        public static readonly Especie Musgon = new Especie("Musgón", Tipo.Planta, 28, 11, 13, 6, Embestida, Hojarasca);

        public static readonly Especie[] Iniciales = { Ascuin, Gotin, Brotel };
        public static readonly Especie[] Salvajes = { Ascuin, Gotin, Brotel, Pelusin, Llamaron, Musgon };
    }
}
