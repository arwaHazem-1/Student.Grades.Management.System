// Quick checks of the core logic (no GUI).
// Build first, then run from any folder:  dotnet fsi tests/LogicTests.fsx
#r "../src/StudentGrades/bin/Debug/net8.0/StudentGrades.dll"

open StudentGrades
open StudentGrades.Domain

let mutable failures = 0

let check name cond =
    if cond then
        printfn "  ok    %s" name
    else
        failures <- failures + 1
        printfn "  FAIL  %s" name

let g s v : Grade = { Subject = s; Score = v }
let mk id name grades : Student = { Id = id; Name = name; Grades = grades }

let a = mk 1 "A" [ g "Math" 90.0; g "CS" 80.0 ]
let b = mk 2 "B" [ g "Math" 40.0; g "CS" 50.0 ]
let c = mk 3 "C" []
let db = [ a; b; c ]

printfn "Database"
check "find student by id" (Database.tryFind 2 db = Some b)
check "unknown id -> None" (Database.tryFind 99 db = None)
check "next id" (Database.nextId db = 4 && Database.nextId [] = 1)
check "sample has 10 students" (Database.sample.Length = 10)
check "original list unchanged (immutability)" (db.Length = 3)

printfn "Individual student averages"
check "student average" (Statistics.average a = Some 85.0 && Statistics.average b = Some 45.0)
check "no grades -> no average" (Statistics.average c = None)
check "letter grades"
    ([ 100.0; 90.0; 89.9; 80.0; 79.9; 70.0; 69.9; 60.0; 59.9; 0.0 ]
     |> List.map Rules.letter = [ "A"; "A"; "B"; "B"; "C"; "C"; "D"; "D"; "F"; "F" ])

printfn "%s" (if failures = 0 then "\nAll checks passed." else sprintf "\n%d check(s) FAILED." failures)
exit failures
