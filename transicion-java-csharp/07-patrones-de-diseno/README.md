# 07 - Design patterns in games

Seven console exercises on the design patterns most used in game code. Each exercise checks itself and prints a green or red mark per check.

## Run

```bash
dotnet run              # interactive menu
dotnet run -- 3         # run exercise 3 only
dotnet run -- todos     # run every exercise; exit code 1 if a check fails
```

## Exercises

| # | Pattern | Game example |
| --- | --- | --- |
| 1 | Singleton with `Lazy<T>` | A thread-safe `GameManager` |
| 2 | Object pool | Recycled bullets |
| 3 | Observer with `IObservable<T>` | Health bar, sound and achievements |
| 4 | Command | Remappable controls, undo and replay |
| 5 | Strategy | Patrol, chase and flee behaviours |
| 6 | Factory | Enemy waves loaded from text |
| 7 | Decorator | Stackable weapon upgrades |
