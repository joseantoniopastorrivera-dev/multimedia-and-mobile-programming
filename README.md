<p align="center">
  <img src="docs/assets/header.svg" alt="Multimedia and Mobile: PMDM, 2nd year of DAM, C# and Unity" width="100%">
</p>

<p align="center"><b>Coursework for Multimedia and Mobile Programming (PMDM): from Java to C#, console logic and Unity.</b></p>

2nd year of DAM (Multiplatform Application Development), IES Isidra de Guzmán. The repository follows the practice blocks and contents of the course.

```text
+------------------------+     +------------------+     +------------------+
| transicion-java-csharp | --> |  fichas-unity    | --> | proyectos-unity  |
| C# console, .NET 10    |     |  theory sheets   |     | exam and project |
+------------------------+     +------------------+     +------------------+
```

---

## Getting started

```bash
git clone https://github.com/joseantoniopastorrivera-dev/multimedia-and-mobile-programming.git
cd multimedia-and-mobile-programming
dotnet run --project transicion-java-csharp/02-bucles
```

Every console project targets .NET 10 and opens a menu of its exercises. Projects `04` to `09` also take an argument:

```bash
cd transicion-java-csharp/05-colecciones-y-estructuras
dotnet run -- 3       # run exercise 3 only
dotnet run -- todos   # run every exercise; exit code 1 if a check fails
```

The Unity material targets Unity 6 (editor 6000.0.83f1). Import the case study with *Assets > Import Package > Custom Package*.

---

## Course blocks

| Block | Folder | Key idea |
| --- | --- | --- |
| Moving to C# | `transicion-java-csharp/01` to `03` | C# reads like Java with properties, PascalCase methods and `Console` |
| Advanced C# | `transicion-java-csharp/04` to `09` | Each exercise checks itself, so CI runs them as tests |
| Unity theory | `fichas-unity/` | A scene is GameObjects whose components run every frame |
| Unity practice | `proyectos-unity/` | Exam brief, cheat sheet and solution scripts for the first term |

---

## Repository layout

<details>
<summary><b><code>transicion-java-csharp/</code>: console exercises in .NET 10</b></summary>

| Folder | Contents |
| --- | --- |
| `01-conceptos-basicos-y-condicionales/` | Data types, properties, PascalCase methods and conditionals |
| `02-bucles/` | Loops and arrays |
| `03-juegos/` | Interactive console games such as *Piensa y Adivina*; the briefs for *Adivina y Piensa* and *Piensa y Adivina* are in `enunciados/` |
| `04-retos-avanzados/` | Twenty challenges: properties, LINQ, records, delegates, generics, `async`, pattern matching and BFS |
| `05-colecciones-y-estructuras/` | Stacks, queues, sets, sorted and linked collections, `PriorityQueue` and a circular buffer |
| `06-matematicas-para-juegos/` | Interpolation, trigonometry, collisions, `deltaTime`, Bezier curves, seeded randomness and easing |
| `07-patrones-de-diseno/` | Singleton, object pool, observer, command, strategy, factory and decorator |
| `08-ficheros-y-texto/` | Text files, JSON, CSV, regular expressions, cultures, streams and hashes |
| `09-poo-avanzada/` | Inheritance, `new` versus `override`, indexers, overloads, comparers, interfaces and nullable types |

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

<details>
<summary><b><code>proyectos-unity/</code>: first-term Unity exam</b></summary>

| File or folder | Contents |
| --- | --- |
| `examen-unity-temario.md` | Exam format and syllabus |
| `apuntes-examen-unity` | Cheat sheet in Markdown and PDF |
| `guia-examen-unity-paso-a-paso` | Step-by-step editor guide in Markdown and PDF |
| `plataformas/` | Class platformer: install guide, improvement brief and solution scripts |
| `examen-arboles/` | *Arboles* exam: brief, retake guide and solution scripts |

The teacher's `.unitypackage` files stay local: they carry third-party sprites.

</details>

---

## Continuous integration

| Workflow | What it checks |
| --- | --- |
| `exercises.yml` | Builds projects `04` to `09` and runs every exercise with `todos` |
| `markdown-lint.yml` | Lints every Markdown file with markdownlint-cli2 |

---

## Stack

| Area | Tools |
| --- | --- |
| Language | C# on .NET 10 |
| Engine | Unity 6 (6000.0.83f1) |
| CI | GitHub Actions |

---

## Maintainer

| | Name | GitHub | Role |
| --- | --- | --- | --- |
| <img src="https://github.com/joseantoniopastorrivera-dev.png?size=120" width="60" height="60" alt="José Antonio Pastor Rivera"> | **José Antonio Pastor Rivera** | [@joseantoniopastorrivera-dev](https://github.com/joseantoniopastorrivera-dev) | Creator |

&copy; 2025-2026 José Antonio Pastor Rivera, IES Isidra de Guzmán (DAM).
