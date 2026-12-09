using System;
using System.Collections.Generic;

namespace Criaturas.Core
{
    public enum EstadoCombate
    {
        EnCurso,
        Victoria,
        Derrota,
        Captura,
        Huida
    }

    // Un combate contra una criatura salvaje. No pinta nada: cada acción devuelve los mensajes del turno.
    public class Combate
    {
        private readonly Jugador jugador;
        private readonly Random azar;

        public Criatura Activa { get; private set; }
        public Criatura Salvaje { get; }
        public EstadoCombate Estado { get; private set; } = EstadoCombate.EnCurso;

        public Combate(Jugador jugador, Criatura salvaje, Random azar)
        {
            this.jugador = jugador;
            this.azar = azar;
            Salvaje = salvaje;
            Activa = jugador.Equipo.Find(c => !c.EstaDebilitada);
        }

        public List<string> UsarAtaque(int indice)
        {
            var log = new List<string>();
            Ataque mio = Activa.Especie.Ataques[indice];
            Criatura atacante = Activa;

            if (Activa.Velocidad >= Salvaje.Velocidad)
            {
                Golpear(Activa, mio, Salvaje, log);
                if (Estado == EstadoCombate.EnCurso) TurnoSalvaje(log);
            }
            else
            {
                TurnoSalvaje(log);
                // Si la mía se debilitó y salió otra, la nueva no ataca este turno.
                if (Estado == EstadoCombate.EnCurso && Activa == atacante) Golpear(Activa, mio, Salvaje, log);
            }
            return log;
        }

        public List<string> LanzarCapsula()
        {
            var log = new List<string> { "Lanzas una cápsula..." };
            if (azar.NextDouble() < Formulas.ProbabilidadCaptura(Salvaje))
            {
                Estado = EstadoCombate.Captura;
                if (jugador.Equipo.Count < Jugador.MaxEquipo)
                {
                    jugador.Equipo.Add(Salvaje);
                    log.Add($"¡{Salvaje.Nombre} capturado! Se une a tu equipo.");
                }
                else
                {
                    jugador.Almacen.Add(Salvaje);
                    log.Add($"¡{Salvaje.Nombre} capturado! Tu equipo está lleno: lo envías al PC.");
                }
            }
            else
            {
                log.Add($"¡{Salvaje.Nombre} se ha escapado de la cápsula!");
                TurnoSalvaje(log);
            }
            return log;
        }

        public List<string> Huir()
        {
            var log = new List<string>();
            if (Activa.Velocidad >= Salvaje.Velocidad || azar.NextDouble() < 0.5)
            {
                Estado = EstadoCombate.Huida;
                log.Add("Escapas sin problemas.");
            }
            else
            {
                log.Add("¡No puedes huir!");
                TurnoSalvaje(log);
            }
            return log;
        }

        private void TurnoSalvaje(List<string> log) => Golpear(Salvaje, ElegirAtaqueSalvaje(), Activa, log);

        // IA: el ataque con más potencia x efectividad contra mi criatura activa.
        private Ataque ElegirAtaqueSalvaje()
        {
            Ataque mejor = Salvaje.Especie.Ataques[0];
            foreach (Ataque ataque in Salvaje.Especie.Ataques)
            {
                if (Valor(ataque) > Valor(mejor)) mejor = ataque;
            }
            return mejor;
        }

        private double Valor(Ataque ataque) => ataque.Potencia * TablaTipos.Efectividad(ataque.Tipo, Activa.Tipo);

        // "Gotín salvaje" frente a "Gotín": distingue al rival si las dos son de la misma especie.
        private string Etiqueta(Criatura c) => c == Salvaje ? c.Nombre + " salvaje" : c.Nombre;

        private void Golpear(Criatura atacante, Ataque ataque, Criatura defensor, List<string> log)
        {
            int dano = Formulas.CalcularDano(atacante, ataque, defensor, azar);
            defensor.RecibirDano(dano);

            log.Add($"{Etiqueta(atacante)} usa {ataque.Nombre}.");
            double efectividad = TablaTipos.Efectividad(ataque.Tipo, defensor.Tipo);
            if (efectividad > 1) log.Add("¡Es muy eficaz!");
            if (efectividad < 1) log.Add("No es muy eficaz...");
            log.Add($"{Etiqueta(defensor)} pierde {dano} PV.");

            if (!defensor.EstaDebilitada) return;
            log.Add($"{Etiqueta(defensor)} se debilita.");

            if (defensor == Salvaje)
            {
                Estado = EstadoCombate.Victoria;
                return;
            }

            Criatura siguiente = jugador.Equipo.Find(c => !c.EstaDebilitada);
            if (siguiente == null)
            {
                Estado = EstadoCombate.Derrota;
            }
            else
            {
                Activa = siguiente;
                log.Add($"¡Adelante, {siguiente.Nombre}!");
            }
        }
    }
}
