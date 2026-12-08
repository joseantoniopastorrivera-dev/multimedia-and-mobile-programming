# 08 - Files and text

Seven console exercises on saving and reading game data. File exercises write to the system temporary folder and delete what they create. Each exercise checks itself and prints a green or red mark per check.

## Run

```bash
dotnet run              # interactive menu
dotnet run -- 3         # run exercise 3 only
dotnet run -- todos     # run every exercise; exit code 1 if a check fails
```

## Exercises

| # | Topic | Game example |
| --- | --- | --- |
| 1 | `File.WriteAllLines` and `File.ReadAllLines` | A `key=value` save file |
| 2 | `System.Text.Json` | A save game with an inventory dictionary |
| 3 | CSV parsing with validation | An enemy table exported from a spreadsheet |
| 4 | `Regex` with `[GeneratedRegex]` | Player names and chat commands |
| 5 | `CultureInfo` | Scores and dates in Spanish and in files |
| 6 | `StreamWriter` and `StreamReader` | An event log |
| 7 | Base64 and SHA-256 | Detecting edited save files |
