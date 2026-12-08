# 05 - Collections and data structures

Seven console exercises on the .NET collections a game uses every frame. Each exercise checks itself and prints a green or red mark per check.

## Run

```bash
dotnet run              # interactive menu
dotnet run -- 3         # run exercise 3 only
dotnet run -- todos     # run every exercise; exit code 1 if a check fails
```

## Exercises

| # | Topic | Game example |
| --- | --- | --- |
| 1 | `Stack<T>` | Undo and redo in a level editor |
| 2 | `Queue<T>` | Combat turns ordered by speed |
| 3 | `HashSet<T>` and set operations | Unlocked achievements of two players |
| 4 | `SortedDictionary` and `SortedSet` | High-score table with shared places |
| 5 | `LinkedList<T>` | Looping music playlist |
| 6 | `PriorityQueue<TElement, TPriority>` | Dijkstra on a map with terrain costs |
| 7 | Generic circular buffer | Rewinding the player's last positions |
