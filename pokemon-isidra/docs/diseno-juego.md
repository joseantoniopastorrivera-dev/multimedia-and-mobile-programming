# Pokémon Isidra: documento de diseño (GDD)

Juego de captura por turnos para PMDM, ambientado en el IES Isidra de Guzmán, con los profes como personajes en pixel art propio.

> **Cómo leer este documento.** Las decisiones de diseño las toma el grupo. Donde pone **Por decidir (grupo)**, el hueco está vacío a propósito. Los valores marcados como *provisionales* solo existen para que el código compile y los tests pasen: se sustituyen en cuanto el grupo decida.

## 1. Idea y ambientación

**Por decidir (grupo):** qué zonas del instituto son el mapa (pasillos, aulas, patio…), qué es la «hierba alta» (¿pasillos en hora de cambio?), qué es el «centro de curación» (¿cafetería?) y qué se captura (¿profes?, ¿criaturas del instituto?).

## 2. Bucle de juego

Esto sí está decidido: es el alcance elegido para la primera versión (mapa, combate y captura).

```text
 Mapa --(zona de encuentros)--> Combate --(victoria / huida / captura)--> Mapa
   ^                               |
   +----(derrota: vuelves al ------+
         punto de curación)
```

## 3. Fases

| Fase | Contenido | Estado |
| --- | --- | --- |
| 1 | `Core` (lógica en C# puro), tests y versión de consola para probarla | Hecha con valores provisionales |
| 2 | Unity 2D: Tilemap del instituto, escena de combate y sprites del grupo, reutilizando `Core` | Pendiente |
| 3 | Niveles y experiencia, guardado, rival... | Por decidir (grupo) |

## 4. Tipos y tabla de eficacia

**Por decidir (grupo):** cuántos tipos hay, cómo se llaman (¿por asignaturas?, ¿por departamentos?) y quién gana a quién.

*Provisional en el código* (`Tipos.cs`): Normal, Fuego, Agua y Planta en triángulo, con x2 (muy eficaz), x0,5 (poco eficaz) y x1 (neutro).

| Ataque \ Defensor | ... | ... |
| --- | --- | --- |
| ... | | |

## 5. Personajes / criaturas

**Por decidir (grupo):** lista de personajes, su tipo, sus estadísticas, sus ataques y su sprite.

| Nombre | Tipo | Vida | Ataque | Defensa | Velocidad | Ataques | Sprite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ... | | | | | | | |

*Provisional en el código* (`Catalogo.cs`): 6 criaturas de ejemplo (Ascuín, Gotín, Brotel, Pelusín, Llamarón y Musgón).

## 6. Ataques

**Por decidir (grupo).**

| Ataque | Tipo | Potencia | Quién lo usa |
| --- | --- | --- | --- |
| ... | | | |

*Provisional en el código*: Embestida, Zarpazo, Tizón, Salpicón y Hojarasca.

## 7. Fórmulas

**Por decidir (grupo):** cada fórmula se puede cambiar. Estas son las *provisionales* que hay en `Formulas.cs`, `Modelos.cs` y `Combate.cs`:

- **Estadísticas por nivel:** `Vida = VidaBase + 3·nivel`; `Ataque`, `Defensa` y `Velocidad` = base + nivel.
- **Daño:** `base = potencia · ataque / defensa / 5 + 1`; `daño = base · eficacia · azar(0,85-1,0)`, truncado y como mínimo 1.
- **Orden del turno:** ataca primero la más rápida; si empatan, la del jugador.
- **Captura:** `probabilidad = 0,15 + 0,75 · (1 - vida / vidaMáx)`.
- **Huir:** siempre si eres igual de rápido o más; si no, 50 %.
- **IA rival:** elige el ataque con más `potencia · eficacia`.

## 8. Reglas

**Por decidir (grupo).** *Provisionales*: equipo de 6 como máximo; si la criatura activa se debilita sale la siguiente; si no queda ninguna, vuelves al punto de curación con el equipo curado.

## 9. Arquitectura

Esto sí está decidido: es lo técnico, no el diseño del juego.

```text
 Criaturas.Core (netstandard2.1, C# 9)    <-- lógica pura, sin Console ni Unity
   Tipo, TablaTipos, Ataque, Especie, Criatura, Catalogo, Formulas, Combate
        ^                    ^                      ^
        |                    |                      |
 Criaturas.Consola     Criaturas.Tests         (fase 2) Unity: los mismos .cs
 (banco de pruebas)    (xUnit)                 copiados a Assets/Scripts/Core
```

- **El juego final es el de Unity.** La consola es un banco de pruebas: sirve para jugar la lógica en segundos, sin abrir el editor. `dotnet run` solo arranca esa versión de pruebas. Unity compila los mismos `.cs` por su cuenta y no usa `dotnet run`.
- `Core` apunta a `netstandard2.1` con C# 9 porque es lo que admite Unity 6, así el compilador avisa si se usa algo que Unity no entiende.
- El azar entra como un `Random` inyectado, para que los tests den resultados exactos.
- `Combate` no pinta nada, devuelve mensajes: la consola los imprime y Unity los mostrará en la interfaz.

## 10. Controles de la versión de consola

- Mapa: `w`, `a`, `s` y `d` + Enter (se pueden encadenar: `ddds`), `e` muestra el equipo y `q` sale.
- Combate: `1` Luchar (luego el número del ataque), `2` Cápsula y `3` Huir.
- `dotnet run --project pokemon-isidra/consola/Criaturas.Consola -- 42` fija la semilla para repetir una partida.
