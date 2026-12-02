using System;

namespace Criaturas.Core
{
    public class Ataque
    {
        public string Nombre { get; }
        public Tipo Tipo { get; }
        public int Potencia { get; }

        public Ataque(string nombre, Tipo tipo, int potencia)
        {
            Nombre = nombre;
            Tipo = tipo;
            Potencia = potencia;
        }
    }

    // La "ficha" de la especie: igual para todos los Ascuín del juego.
    public class Especie
    {
        public string Nombre { get; }
        public Tipo Tipo { get; }
        public int VidaBase { get; }
        public int AtaqueBase { get; }
        public int DefensaBase { get; }
        public int VelocidadBase { get; }
        public Ataque[] Ataques { get; }

        public Especie(string nombre, Tipo tipo, int vida, int ataque, int defensa, int velocidad, params Ataque[] ataques)
        {
            Nombre = nombre;
            Tipo = tipo;
            VidaBase = vida;
            AtaqueBase = ataque;
            DefensaBase = defensa;
            VelocidadBase = velocidad;
            Ataques = ataques;
        }
    }

    // Un ejemplar concreto: tiene nivel y vida actual propios.
    public class Criatura
    {
        public Especie Especie { get; }
        public int Nivel { get; }
        public int Vida { get; private set; }

        public string Nombre => Especie.Nombre;
        public Tipo Tipo => Especie.Tipo;
        public int VidaMax => Especie.VidaBase + 3 * Nivel;
        public int Ataque => Especie.AtaqueBase + Nivel;
        public int Defensa => Especie.DefensaBase + Nivel;
        public int Velocidad => Especie.VelocidadBase + Nivel;
        public bool EstaDebilitada => Vida == 0;

        public Criatura(Especie especie, int nivel)
        {
            Especie = especie;
            Nivel = nivel;
            Vida = VidaMax;
        }

        public void RecibirDano(int dano) => Vida = Math.Max(0, Vida - dano);

        public void Curar() => Vida = VidaMax;

        public override string ToString() => $"{Nombre} Nv{Nivel} ({Tipo}) PV {Vida}/{VidaMax}";
    }
}
