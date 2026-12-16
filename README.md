# Student Grades Management System (F#)

A desktop app written in **F#** to manage and analyse student grades. It uses an
**Avalonia** GUI built with **Avalonia.FuncUI** in the Model–View–Update (MVU) style.

## Features → where they are in the code

| Requirement | Implementation |
|---|---|
| Student data in F# records / lists | `Domain.fs`: `Student = { Id; Name; Grades: Grade list }`; `Database.fs`: `Db = Student list` |
| Saving / loading data | `Storage.fs`: JSON save (`save`, `saveAsync`) and load (`load`) |

## Run it

You need the .NET 8 SDK.

```bash
dotnet run --project src/StudentGrades
```

Data is saved in `./data/students.json`, which is created with 10 sample students the first time the app starts.

## Tests

```bash
dotnet build src/StudentGrades
dotnet fsi tests/LogicTests.fsx
```

## Project layout

```
src/StudentGrades/
  Domain.fs         types: Student, Grade
  Database.fs       the student list, lookups, sample data
  Storage.fs        JSON save / load
  State.fs          Model and initial state (MVU)
  Program.fs        window, styles, entry point
tests/LogicTests.fsx
```
