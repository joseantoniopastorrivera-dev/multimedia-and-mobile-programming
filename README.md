<p align="center">
  <img src="docs/assets/header.svg" alt="Multimedia and Mobile: PMDM, 2nd year of DAM, C# and Unity" width="100%">
</p>

<p align="center"><b>Coursework for Multimedia and Mobile Programming (PMDM): from Java to C#, console logic and Unity.</b></p>

2nd year of DAM (Multiplatform Application Development), IES Isidra de Guzmán. The repository follows the practice blocks and contents of the course.

---

## Course blocks

| Block | Focus |
| --- | --- |
| Moving to C# | Key differences from Java, execution flow, `Console`, auto-implemented properties, strings and collections (`List<T>`) |
| Algorithms and logic | Problem solving with loops, advanced conditionals and structured functions |
| Unity development | The engine, GameObjects and `Transform`, the Input System, prefabs and instantiation, collisions, time, coroutines and object-oriented scripting in C# |

---

## Repository layout

<details>
<summary><b><code>transicion-java-csharp/</code>: console exercises in .NET</b></summary>

| Folder | Contents |
| --- | --- |
| `01-conceptos-basicos-y-condicionales/` | Data types, properties, PascalCase methods and conditionals |
| `02-bucles/` | Loops and arrays |
| `03-juegos/` | Interactive console games such as *Piensa y Adivina*; the briefs for *Adivina y Piensa* and *Piensa y Adivina* are in `enunciados/` |

</details>

<details>
<summary><b><code>pokemon-isidra/</code>: turn-based capture game set in the school (group project)</b></summary>

| Folder | Contents |
| --- | --- |
| `docs/` | Game design document: types, characters, moves and formulas, decided by the group |
| `consola/Criaturas.Core/` | Pure game logic in `netstandard2.1` and C# 9, ready to copy into Unity |
| `consola/Criaturas.Tests/` | xUnit tests for type effectiveness, damage, capture and combat |
| `consola/Criaturas.Consola/` | Console test bench with an ASCII map, encounters, combat and capture |

</details>

<details>
<summary><b><code>fichas-unity/</code>: Unity theory sheets for the first term</b></summary>

| Sheets | Topics |
| --- | --- |
| `ficha-01` to `ficha-03` | The Unity editor, workspace and windows, and the GameObject |
| `ficha-04` to `ficha-07` | `Vector2` and `Vector3`, `Transform`, the new Input System and `[SerializeField]` |
| `ficha-08` to `ficha-11` | `Instantiate`, prefabs, 2D collisions and triggers, and `Destroy` |
| `ficha-12` to `ficha-14` | Time (`Time.deltaTime` and frame rate), coroutines and `Random` |
| `caso-practico/` | Unity package (`.unitypackage`) with the case study that illustrates the sheets |

</details>

---

## Stack

| Area | Tools |
| --- | --- |
| Language | C# (.NET, Visual Studio) |
| Engine | Unity 6 |

---

## Maintainer

| | Name | GitHub | Role |
| --- | --- | --- | --- |
| <img src="https://github.com/joseantoniopastorrivera-dev.png?size=120" width="60" height="60" alt="José Antonio Pastor Rivera"> | **José Antonio Pastor Rivera** | [@joseantoniopastorrivera-dev](https://github.com/joseantoniopastorrivera-dev) | Student |

&copy; 2025-2026 José Antonio Pastor Rivera, IES Isidra de Guzmán (DAM).
