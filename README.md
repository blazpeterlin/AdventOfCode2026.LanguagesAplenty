# AdventOfCode2026.LanguagesAplenty
Advent Of Code 2026, one language per day

| Day | Folder | Language | Run (from the day folder) |
|---|---|---|---|
| 1 | `day01-sql` | SQL (DuckDB) | `duckdb -c ".read main.sql"` |
| 2 | `day02-lua` | Lua | `lua main.lua` |
| 3 | `day03-ruby` | Ruby | `ruby main.rb` |
| 4 | `day04-powershell` | PowerShell | `pwsh main.ps1` |
| 5 | `day05-go` | Go | `go run .` |
| 6 | `day06-clojure` | Clojure | `clj -M main.clj` or `bb main.clj` |
| 7 | `day07-typescript` | TypeScript | `npm install` once, then `npm start` (type-check: `npm run check`) |
| 8 | `day08-julia` | Julia | `julia main.jl` |
| 9 | `day09-python` | Python (strict typing) | `python main.py` (type-check: `mypy main.py`) |
| 10 | `day10-kotlin` | Kotlin | `gradle run` |
| 11 | `day11-fsharp` | F# | `dotnet run` |
| 12 | `day12-csharp` | C# | `dotnet run` |

Puzzle inputs (`input*.txt`) are git-ignored.

Day 12 reads `input.txt` into a list of strings independently of the search helpers.
`BfsVibed.Find` searches a map of points to `GridNode` values, with walls and unit-cost
moves. Missing points are impassable. `BfsVibed.FindWeighted` uses Dijkstra's algorithm
on a map of `WeightedGridNode` values. Each node stores six nullable costs for its
pairs of sides; null means that passage is blocked. Passage costs are non-negative and
the same in either direction. A weighted search starts and ends at a particular side
of a node, represented by `WeightedGridState`. Crossing between adjacent nodes' touching
sides costs zero; a missing neighbor cannot be crossed. Costs therefore include each
node passage made, including the destination node if its exit side is the destination.
Both searches return minimum costs and predecessors for reachable states and can
reconstruct paths. X increases right and Y increases down.
