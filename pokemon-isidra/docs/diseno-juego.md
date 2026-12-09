# Pokémon Isidra: documento de diseño (GDD)

Juego de captura por turnos para PMDM, ambientado en el IES Isidra de Guzmán, con los profes como personajes en pixel art propio.

> **Cómo leer este documento.** Las decisiones de diseño las toma el grupo. Donde pone **Por decidir (grupo)**, el hueco está vacío a propósito. Los valores marcados como *provisionales* solo existen para que el código compile y los tests pasen: se sustituyen en cuanto el grupo decida.

## 1. Idea y ambientación

**Decidido:**

- Mini juego de captura al estilo de la tercera generación: triángulo de iniciales Fuego, Agua y Planta. Las criaturas son originales, diseñadas y dibujadas por el grupo (no se usan Pokémon reales).
- Los profes son **entrenadores**. Son tres: uno de Fuego, otro de Agua y otro de Planta.
- En la hierba se capturan criaturas salvajes.
- El punto de curación es una **máquina de café**. Al lado tiene un **PC**, el almacén de criaturas (reglas en la sección 8).

Mapa:

```text
 +----------------------+
 |  SALA DE INICIO      |   <-- apareces aquí (no tiene por qué ser cubierta)
 |  """" hierba """"    |   <-- capturas y entrenas
 +----------+-----------+
            |
  ===== PASILLO ==================================================
   [café] --> Profe 1 --> [café] --> Profe 2 --> [café] --> Profe 3 --> FIN
              (bloquea el paso)     (bloquea el paso)       (final)
```

«Profe 1», «Profe 2» y «Profe 3» son posiciones en el pasillo, no personas: en cada partida los profes y sus tipos salen en orden **aleatorio**, así que el primero puede ser de Agua, de Planta o de Fuego (sección 5).

## 2. Bucle de juego

**Decidido:**

```text
 Hierba --(encuentro)--> Combate salvaje --(victoria / huida / captura)--> Hierba
 Pasillo --(llegas a un profe)--> Combate de entrenador --(victoria)--> se abre el paso
 Derrota --> vuelves a la última máquina de café, con el equipo curado
 Vencer al profe 3 --> fin del juego
```

- A las criaturas de un profe no se las puede capturar ni se puede huir de su combate.
- Un profe vencido no vuelve a retarte.

## 3. Fases

| Fase | Contenido | Estado |
| --- | --- | --- |
| 1 | `Core` (lógica en C# puro), tests y versión de consola para probarla | Hecha con valores provisionales |
| 2 | Unity 2D: Tilemap del instituto, escena de combate y sprites del grupo, reutilizando `Core` | Pendiente |
| 1b | `Core`: equipo máximo de 4 y PC, experiencia y tope de nivel, entrenadores y hierba por etapas | Pendiente (diseño decidido, secciones 5, 7 y 8) |
| 3 | Guardado y extras | Por decidir (grupo) |

## 4. Tipos y tabla de eficacia

**Decidido:** tres tipos en triángulo, **Fuego**, **Agua** y **Planta**: Fuego gana a Planta, Planta gana a Agua y Agua gana a Fuego.

| Ataque \ Defensor | Fuego | Agua | Planta |
| --- | --- | --- | --- |
| Fuego | x0,5 | x0,5 | x2 |
| Agua | x2 | x0,5 | x0,5 |
| Planta | x0,5 | x2 | x0,5 |

*Provisional en el código* (`Tipos.cs`): los multiplicadores x2 (muy eficaz) y x0,5 (poco eficaz, también contra el mismo tipo), y un cuarto tipo, Normal, neutro (x1) contra todos.

**Por decidir (grupo):** si se queda el tipo Normal (la propuesta de especies de la sección 5 incluye 1-2 de tipo Normal).

## 5. Personajes / criaturas

**Por decidir (grupo):** lista de personajes, su tipo, sus estadísticas, sus ataques y su sprite.

| Nombre | Tipo | Vida | Ataque | Defensa | Velocidad | Ataques | Sprite |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ... | | | | | | | |

*Provisional en el código* (`Catalogo.cs`): 6 criaturas de ejemplo (Ascuín, Gotín, Brotel, Pelusín, Llamarón y Musgón).

**Decidido: presupuesto de estadísticas** (suma de vida, ataque, defensa y velocidad base), para que nada de la hierba supere a lo mejor de los profes:

| Categoría | Suma base | Probabilidad en la hierba | Nivel en la hierba |
| --- | --- | --- | --- |
| Común | ~50-55 | 60 % | 3-4 |
| Poco común | ~56-62 | 30 % | 3-4 |
| Rara | ~63-66 | 10 % | 3-5 |
| As de un profe | ~68-72 | No sale en la hierba | La del profe |

Los niveles de la tabla son los de la primera etapa de la hierba; en las siguientes la hierba sube de nivel (sección 7).

**Por decidir (grupo):** unas 8 especies (3 iniciales, 1-2 más por tipo y 1-2 de tipo Normal), sus nombres, estadísticas y sprites, y el nivel de la inicial.

### Entrenadores (profes)

**Decidido:**

- El orden de los profes y de sus tipos es **aleatorio** en cada partida: el primero puede ser de Agua, de Planta o de Fuego. Lo que no cambia son los niveles, que van por posición: el primero que te encuentras lleva siempre 15 · 16 · 17, sea quien sea.
- Cada profe define qué criaturas lleva; el hueco que ocupa en el pasillo pone sus niveles.

| Posición en el pasillo | Niveles del equipo |
| --- | --- |
| 1.º profe | 15 · 16 · 17 |
| 2.º profe | 17 · 18 · 19 |
| 3.º profe (final) | 18 · 19 · 20 |

**Por decidir (grupo):** sus criaturas. Propuesta pendiente de aprobar: 2 de su tipo y 1 de otro, para que una sola criatura del tipo contrario no barra al profe entero.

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

**Decidido: experiencia y niveles.**

- Cada criatura rival vencida de nivel *x* da **5·*x*** de experiencia, sea salvaje o de un profe.
- La experiencia se **reparte a partes iguales entre todo el equipo**, debilitadas incluidas. Si no sale exacta, el sobrante se lo lleva la primera criatura del equipo; si no puede (ya está en el nivel 20), la siguiente, y así.
- Capturar no da experiencia.
- Pasar del nivel *n* al *n+1* cuesta *n* de experiencia. Es igual para todas las especies.
- Tope de nivel: **20**. La experiencia que sobra al llegar al tope se pierde.
- La hierba sube de nivel por etapas:

| Etapa | Nivel en la hierba |
| --- | --- |
| Al empezar | 3-5 |
| Tras vencer al 1.º profe | 8-10 |
| Tras vencer al 2.º profe | 12-14 |

Los niveles de las etapas son una propuesta: se validan con un simulador antes de darlos por buenos.

## 8. Reglas

**Decidido:**

- Equipo de **4 criaturas como máximo**.
- Te curas en la máquina de café, que está antes de cada profe.
- Junto a la máquina de café está el **PC**, el almacén de criaturas:
  - **Depositar:** pasa una criatura del equipo al PC, siempre que quede en el equipo al menos una criatura sin debilitar: no puedes salir del PC con el equipo debilitado.
  - **Retirar:** pasa una criatura del PC al equipo, siempre que el equipo tenga menos de 4.
  - Si capturas con el equipo lleno, la criatura capturada va directamente al PC.
  - Toda criatura que llega al PC, depositada o capturada, se cura por completo.
- Si la criatura activa se debilita, sale la siguiente; si no queda ninguna, vuelves a la última máquina de café con el equipo curado.

## 9. Arquitectura

Esto sí está decidido: es lo técnico, no el diseño del juego.

```text
 Criaturas.Core (netstandard2.1, C# 9)    <-- lógica pura, sin Console ni Unity
   Tipo, TablaTipos, Ataque, Especie, Criatura, Catalogo, Formulas, Jugador, Combate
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
