# Brezal: documento de diseño (GDD)

Juego de captura de criaturas por turnos, original, hecho por gusto para PMDM. Mismo género que los clásicos de captura, pero con criaturas, nombres, ataques y arte propios.

## 1. Idea

Exploras el brezal, un mapa pequeño con hierba alta. Al pisar la hierba pueden salir criaturas salvajes: las debilitas en combate por turnos y las capturas con cápsulas para ampliar tu equipo.

## 2. Bucle de juego

```text
 Mapa --(pisas hierba, 20 %)--> Combate --(victoria / huida / captura)--> Mapa
   ^                               |
   +----(derrota: vuelves al ------+
         centro con el equipo curado)
```

## 3. Fases

| Fase | Contenido | Estado |
|---|---|---|
| 1 | `Core` (lógica en C# puro), tests y juego de consola con mapa ASCII | En curso |
| 2 | Unity 2D: Tilemap con hierba, escena de combate con barras de vida, reutilizando `Core` | Pendiente |
| 3 | (Opcional) Niveles y experiencia, guardado en JSON, entrenador rival | Fuera de alcance |

## 4. Tipos

Cuatro tipos en un triángulo, más uno neutro:

```text
   Fuego --> Planta --> Agua --> Fuego      (A --> B: A es muy eficaz contra B)
   Normal: neutro contra todo y contra él todo es neutro
```

| Ataque \ Defensor | Normal | Fuego | Agua | Planta |
|---|---|---|---|---|
| Normal | x1 | x1 | x1 | x1 |
| Fuego | x1 | x0,5 | x0,5 | x2 |
| Agua | x1 | x2 | x0,5 | x0,5 |
| Planta | x1 | x0,5 | x2 | x0,5 |

## 5. Criaturas

Estadísticas base (las finales suman el nivel, ver sección 7):

| Criatura | Tipo | Vida | Ataque | Defensa | Velocidad | Ataques | Forma (arte) |
|---|---|---|---|---|---|---|---|
| Ascuín | Fuego | 20 | 12 | 8 | 12 | Embestida, Tizón | Círculo rojo |
| Gotín | Agua | 22 | 10 | 10 | 10 | Embestida, Salpicón | Círculo azul |
| Brotel | Planta | 24 | 10 | 11 | 8 | Embestida, Hojarasca | Círculo verde |
| Pelusín | Normal | 18 | 9 | 8 | 14 | Embestida, Zarpazo | Círculo gris |
| Llamarón | Fuego | 26 | 14 | 10 | 11 | Zarpazo, Tizón | Cuadrado rojo |
| Musgón | Planta | 28 | 11 | 13 | 6 | Embestida, Hojarasca | Cuadrado verde |

Iniciales a elegir: Ascuín, Gotín y Brotel. Salvajes en la hierba: todas, a nivel 3-5.

## 6. Ataques

| Ataque | Tipo | Potencia |
|---|---|---|
| Embestida | Normal | 35 |
| Zarpazo | Normal | 40 |
| Tizón | Fuego | 40 |
| Salpicón | Agua | 40 |
| Hojarasca | Planta | 40 |

## 7. Fórmulas

- **Estadísticas por nivel:** `Vida = VidaBase + 3·nivel`; `Ataque`, `Defensa` y `Velocidad` = base + nivel.
- **Daño:** `base = potencia · ataque / defensa / 5 + 1`; `daño = base · efectividad · azar(0,85-1,0)`, truncado y como mínimo 1.
  Ejemplo: Ascuín Nv5 (ataque 17) usa Tizón (40) contra Brotel Nv5 (defensa 16): `base = 9,5`, `x2 = 19`, con el azar mínimo `x0,85 = 16` PV.
- **Orden del turno:** ataca primero la más rápida; si empatan, la tuya.
- **Captura:** `probabilidad = 0,15 + 0,75 · (1 - vida / vidaMáx)`. Con la vida llena, 15 %; casi debilitada, cerca del 90 %.
- **Huir:** siempre si tu criatura es igual de rápida o más; si no, 50 %.
- **IA salvaje:** elige el ataque con más `potencia · efectividad` contra tu criatura.

## 8. Reglas

- Equipo de hasta 6 criaturas. Si capturas con el equipo lleno, la criatura se libera.
- Si tu criatura se debilita, sale automáticamente la siguiente que tenga vida. Si no queda ninguna, pierdes: vuelves al centro y el equipo se cura.
- Pisar el centro (`C`) cura a todo el equipo.

## 9. Arquitectura

```text
 Criaturas.Core (netstandard2.1, C# 9)    <-- sin Console: devuelve mensajes
   Tipo, TablaTipos, Ataque, Especie, Criatura, Catalogo, Formulas, Combate
        ^                    ^                      ^
        |                    |                      |
 Criaturas.Consola     Criaturas.Tests         (fase 2) Unity copia los .cs
 (net10.0: mapa ASCII) (net10.0, xUnit)        de Core en Assets/Scripts/Core
```

- `Core` apunta a `netstandard2.1` con C# 9 porque es lo que admite Unity 6. Así el compilador avisa si usamos algo que Unity no entiende.
- El azar entra como un `Random` inyectado: en los tests se pasa uno con valor fijo y los resultados son exactos.
- `Combate` no escribe en pantalla, devuelve una lista de mensajes. La consola los imprime con `Console.WriteLine` y Unity los mostrará en un `TextMeshPro`.

## 10. Controles (consola)

- Mapa: `w`, `a`, `s` y `d` + Enter (se pueden encadenar: `ddds`), `e` muestra el equipo y `q` sale.
- Combate: `1` Luchar (luego el número del ataque), `2` Cápsula y `3` Huir.
- `dotnet run --project juego-criaturas/consola/Criaturas.Consola -- 42` fija la semilla para repetir una partida.
