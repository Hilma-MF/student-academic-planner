# Student Planner

A Windows desktop academic planner for courses, assignments, due dates, and completion tracking.

## Run

Install the .NET 9 SDK, then run from this folder:

```powershell
dotnet run --project StudentPlanner.csproj
```

To build without launching:

```powershell
dotnet build StudentPlanner.csproj
```

## Features

- Add, edit, and remove courses, with optional course codes and instructor names.
- Create, edit, complete, and remove assignments with a due date, priority, course, and notes.
- Dashboard counts for open work, work due in the next seven days, and overdue work.
- Search assignments by title, notes, or course; filter by course, completion state, or due date.
- Local JSON storage at `%LOCALAPPDATA%\StudentPlanner\planner-data.json`.
- Keyboard shortcuts: `Ctrl+N` adds an assignment, `Ctrl+Shift+N` adds a course, and `Ctrl+F` focuses assignment search.

Removing a course also removes its linked assignments after a confirmation prompt.
