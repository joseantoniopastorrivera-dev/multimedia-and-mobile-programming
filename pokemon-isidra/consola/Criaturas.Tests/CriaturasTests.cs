using Criaturas.Core;

namespace Criaturas.Tests;

// Random con NextDouble fijo: hace que daño, captura y huida sean exactos.
internal class AzarFijo(double valor) : Random
{
    public override double NextDouble() => valor;
}

// Crea un jugador con estas criaturas en el equipo.
internal static class Partida
{
    public static Jugador ConEquipo(params Criatura[] criaturas)
    {
        var jugador = new Jugador();
        jugador.Equipo.AddRange(criaturas);
        return jugador;
    }
}

public class TablaTiposTests
{
    [Theory]
    [InlineData(Tipo.Fuego, Tipo.Planta, 2.0)]
    [InlineData(Tipo.Planta, Tipo.Agua, 2.0)]
    [InlineData(Tipo.Agua, Tipo.Fuego, 2.0)]
    [InlineData(Tipo.Fuego, Tipo.Agua, 0.5)]
    [InlineData(Tipo.Fuego, Tipo.Fuego, 0.5)]
    [InlineData(Tipo.Normal, Tipo.Fuego, 1.0)]
    [InlineData(Tipo.Agua, Tipo.Normal, 1.0)]
    public void Efectividad_SigueElTriangulo(Tipo ataque, Tipo defensor, double esperado)
    {
        Assert.Equal(esperado, TablaTipos.Efectividad(ataque, defensor));
    }
}

public class FormulasTests
{
    [Fact]
    public void Dano_MuyEficaz_EjemploDelGdd()
    {
        var ascuin = new Criatura(Catalogo.Ascuin, 5);
        var brotel = new Criatura(Catalogo.Brotel, 5);

        // base = 40 * 17 / 16 / 5 + 1 = 9,5 -> x2 = 19 -> x0,85 = 16,15 -> 16
        Assert.Equal(16, Formulas.CalcularDano(ascuin, Catalogo.Tizon, brotel, new AzarFijo(0)));
    }

    [Fact]
    public void Dano_PocoEficaz()
    {
        var ascuin = new Criatura(Catalogo.Ascuin, 5);
        var gotin = new Criatura(Catalogo.Gotin, 5);

        // base = 40 * 17 / 15 / 5 + 1 = 10,07 -> x0,5 -> x0,85 = 4,28 -> 4
        Assert.Equal(4, Formulas.CalcularDano(ascuin, Catalogo.Tizon, gotin, new AzarFijo(0)));
    }

    [Fact]
    public void Captura_VidaLlena15_Debilitada90()
    {
        var brotel = new Criatura(Catalogo.Brotel, 5);
        Assert.Equal(0.15, Formulas.ProbabilidadCaptura(brotel), 3);

        brotel.RecibirDano(brotel.VidaMax);
        Assert.Equal(0.90, Formulas.ProbabilidadCaptura(brotel), 3);
    }
}

public class CombateTests
{
    [Fact]
    public void LaMasRapidaAtacaPrimero_YLaIaEligeSuMejorAtaque()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Musgon, 5));    // velocidad 11
        var combate = new Combate(jugador, new Criatura(Catalogo.Pelusin, 5), new AzarFijo(0)); // velocidad 19

        var log = combate.UsarAtaque(0);

        Assert.Equal("Pelusín salvaje usa Zarpazo.", log[0]);
    }

    [Fact]
    public void Capsula_ConSuerte_CapturaYAnadeAlEquipo()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5));
        var combate = new Combate(jugador, new Criatura(Catalogo.Gotin, 3), new AzarFijo(0));

        combate.LanzarCapsula();

        Assert.Equal(EstadoCombate.Captura, combate.Estado);
        Assert.Equal(2, jugador.Equipo.Count);
    }

    [Fact]
    public void Capsula_FallaConVidaLlena_YElSalvajeContraataca()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5));
        var combate = new Combate(jugador, new Criatura(Catalogo.Gotin, 3), new AzarFijo(0.99));

        var log = combate.LanzarCapsula();

        Assert.Equal(EstadoCombate.EnCurso, combate.Estado);
        Assert.Contains("Gotín salvaje usa Salpicón.", log);
        Assert.Single(jugador.Equipo);
    }

    [Fact]
    public void SiSeDebilitaLaActiva_SaleLaSiguiente_YNoAtacaEseTurno()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Brotel, 1), new Criatura(Catalogo.Gotin, 5));
        var combate = new Combate(jugador, new Criatura(Catalogo.Llamaron, 20), new AzarFijo(0));

        var log = combate.UsarAtaque(0);

        Assert.Contains("¡Adelante, Gotín!", log);
        Assert.DoesNotContain(log, linea => linea.StartsWith("Gotín usa"));
        Assert.Equal(EstadoCombate.EnCurso, combate.Estado);
    }

    [Fact]
    public void SinCriaturasEnPie_Derrota()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Brotel, 1));
        var combate = new Combate(jugador, new Criatura(Catalogo.Llamaron, 20), new AzarFijo(0));

        combate.UsarAtaque(0);

        Assert.Equal(EstadoCombate.Derrota, combate.Estado);
    }

    [Fact]
    public void Huir_SiEresMasRapido_SiempreFunciona()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Pelusin, 5));
        var combate = new Combate(jugador, new Criatura(Catalogo.Musgon, 5), new AzarFijo(0.99));

        combate.Huir();

        Assert.Equal(EstadoCombate.Huida, combate.Estado);
    }
}

public class JugadorTests
{
    [Fact]
    public void Depositar_PasaLaCriaturaDelEquipoAlPc()
    {
        var gotin = new Criatura(Catalogo.Gotin, 5);
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5), gotin);

        Assert.True(jugador.Depositar(gotin));
        Assert.Single(jugador.Equipo);
        Assert.Contains(gotin, jugador.Almacen);
    }

    [Fact]
    public void Depositar_LaUltimaDelEquipo_NoSePuede()
    {
        var ascuin = new Criatura(Catalogo.Ascuin, 5);
        var jugador = Partida.ConEquipo(ascuin);

        Assert.False(jugador.Depositar(ascuin));
        Assert.Single(jugador.Equipo);
        Assert.Empty(jugador.Almacen);
    }

    [Fact]
    public void Depositar_UnaQueNoEstaEnElEquipo_NoSePuede()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5), new Criatura(Catalogo.Gotin, 5));

        Assert.False(jugador.Depositar(new Criatura(Catalogo.Brotel, 5)));
        Assert.Equal(2, jugador.Equipo.Count);
        Assert.Empty(jugador.Almacen);
    }

    [Fact]
    public void Retirar_PasaLaCriaturaDelPcAlEquipo()
    {
        var brotel = new Criatura(Catalogo.Brotel, 5);
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5));
        jugador.Almacen.Add(brotel);

        Assert.True(jugador.Retirar(brotel));
        Assert.Equal(2, jugador.Equipo.Count);
        Assert.Empty(jugador.Almacen);
    }

    [Fact]
    public void Retirar_ConElEquipoLleno_NoSePuede()
    {
        var brotel = new Criatura(Catalogo.Brotel, 5);
        var jugador = EquipoLleno();
        jugador.Almacen.Add(brotel);

        Assert.False(jugador.Retirar(brotel));
        Assert.Equal(Jugador.MaxEquipo, jugador.Equipo.Count);
        Assert.Contains(brotel, jugador.Almacen);
    }

    [Fact]
    public void Retirar_UnaQueNoEstaEnElPc_NoSePuede()
    {
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5));

        Assert.False(jugador.Retirar(new Criatura(Catalogo.Brotel, 5)));
        Assert.Single(jugador.Equipo);
    }

    [Fact]
    public void Capturar_ConElEquipoLleno_LaEnviaAlPc()
    {
        var jugador = EquipoLleno();
        var salvaje = new Criatura(Catalogo.Gotin, 3);
        var combate = new Combate(jugador, salvaje, new AzarFijo(0));

        var log = combate.LanzarCapsula();

        Assert.Equal(EstadoCombate.Captura, combate.Estado);
        Assert.Equal(Jugador.MaxEquipo, jugador.Equipo.Count);
        Assert.Contains(salvaje, jugador.Almacen);
        Assert.Contains("¡Gotín capturado! Tu equipo está lleno: lo envías al PC.", log);
    }

    [Fact]
    public void Depositar_LaUnicaSinDebilitar_NoSePuede()
    {
        var debilitada = new Criatura(Catalogo.Gotin, 5);
        debilitada.RecibirDano(debilitada.VidaMax);
        var sana = new Criatura(Catalogo.Ascuin, 5);
        var jugador = Partida.ConEquipo(debilitada, sana);

        Assert.False(jugador.Depositar(sana));
        Assert.Equal(2, jugador.Equipo.Count);
        Assert.Empty(jugador.Almacen);
    }

    [Fact]
    public void Depositar_UnaDebilitada_LlegaAlPcCurada()
    {
        var debilitada = new Criatura(Catalogo.Gotin, 5);
        debilitada.RecibirDano(debilitada.VidaMax);
        var jugador = Partida.ConEquipo(new Criatura(Catalogo.Ascuin, 5), debilitada);

        Assert.True(jugador.Depositar(debilitada));
        Assert.Equal(debilitada.VidaMax, debilitada.Vida);
    }

    [Fact]
    public void Capturar_ConElEquipoLleno_LlegaAlPcCurada()
    {
        var salvaje = new Criatura(Catalogo.Gotin, 3);
        salvaje.RecibirDano(10);
        var combate = new Combate(EquipoLleno(), salvaje, new AzarFijo(0));

        combate.LanzarCapsula();

        Assert.Equal(salvaje.VidaMax, salvaje.Vida);
    }

    private static Jugador EquipoLleno() => Partida.ConEquipo(
        new Criatura(Catalogo.Ascuin, 5), new Criatura(Catalogo.Gotin, 5),
        new Criatura(Catalogo.Brotel, 5), new Criatura(Catalogo.Pelusin, 5));
}
