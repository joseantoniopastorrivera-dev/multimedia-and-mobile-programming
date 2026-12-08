# 06 - Math for games

Seven console exercises on the math behind movement, collisions and animation, written with `float` and `System.Numerics.Vector2`, as in Unity. Each exercise checks itself and prints a green or red mark per check.

## Run

```bash
dotnet run              # interactive menu
dotnet run -- 3         # run exercise 3 only
dotnet run -- todos     # run every exercise; exit code 1 if a check fails
```

## Exercises

| # | Topic | Game example |
| --- | --- | --- |
| 1 | `Lerp`, `InverseLerp`, `Clamp`, `Remap`, `SmoothStep` | Health bar width and a following camera |
| 2 | Trigonometry with `Atan2`, `Sin` and `Cos` | Turret aim, orbits and an enemy view cone |
| 3 | AABB and circle collisions | Pushing the player out of the floor |
| 4 | `deltaTime` and semi-implicit Euler | A jump that is the same at 30 and 144 FPS |
| 5 | Bézier curves and De Casteljau | Homing projectile path and arc length |
| 6 | Seeded `Random`, Fisher-Yates, weighted loot | Reproducible shuffles and drop tables |
| 7 | Easing functions and a tween | A UI panel that slides in |
