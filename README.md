# Bowling League

A bowling-league roster viewer built with ASP.NET Core MVC over a classic
relational schema: bowlers belong to teams and have scores, match games,
tournaments, and weekly ratings (`Bowler`, `Team`, `BowlerScore`,
`MatchGame`, `Tournament`, `TourneyMatch`, plus lookup tables). The app
lists bowlers with team filtering, backed by Entity Framework Core and a
seeded SQLite database.

Built for a university web development course (spring 2021, group project).

Upgraded July 2026 from .NET Core 3.1 / EF 5 to **.NET 10 (LTS) / EF Core
10** with a minimal-hosting `Program.cs`.

## Stack

- ASP.NET Core MVC on .NET 10 (C#), view components under `Components/`
- Entity Framework Core 10 with SQLite (`BowlingLeague.sqlite`, committed —
  it is the app data; the schema is the classic Access "Bowling League"
  sample database)
- Bootstrap front end

## Running locally

Requires the .NET 10 SDK.

```bash
dotnet run
```
