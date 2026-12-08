# 09 - Advanced object-oriented programming

Seven console exercises on the C# object-oriented features that differ most from Java. Each exercise checks itself and prints a green or red mark per check.

## Run

```bash
dotnet run              # interactive menu
dotnet run -- 3         # run exercise 3 only
dotnet run -- todos     # run every exercise; exit code 1 if a check fails
```

## Exercises

| # | Topic | Game example |
| --- | --- | --- |
| 1 | `abstract`, `virtual`, `override` and `base` | A role-playing party |
| 2 | `override` versus `new`, and `sealed` | A zombie horde |
| 3 | Indexers | A chess board read with `board["e4"]` |
| 4 | Overloads, optional, named and `params` arguments | Sound effects |
| 5 | `IComparable<T>` and `IComparer<T>` | Sorting heroes |
| 6 | Default interface methods and explicit implementation | Barrels and walls |
| 7 | Nullable types: `int?`, `??`, `??=`, `?.` and `string?` | A player profile |
