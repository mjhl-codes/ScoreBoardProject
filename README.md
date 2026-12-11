# Score Board — COMP2120 Project 01

## Requirements
- .NET 8 SDK
- Visual Studio 2022 or another C# editor

## Run
Open `ScoreBoardProject.csproj` in Visual Studio and press **Ctrl+F5**.

Or, from this folder, run:

```bash
dotnet run
```

## What the program does
- Stores the Top 10 usernames and scores in two parallel arrays.
- Displays the board with a 16-character username column and a 4-character score column.
- Repeats until the user chooses X.
- Validates usernames (1–16 characters) and scores (whole numbers from 0–9999).
- Inserts qualifying scores in descending order and shifts lower entries down.
- Rejects scores lower than the current tenth-place score.

## Important behavior for ties
A new score equal to an existing score is inserted before that existing score. In particular, a score equal to the current tenth-place score qualifies for the board.

Review and understand the code, then make sure the author/date header reflects your own work and course requirements before submitting.
