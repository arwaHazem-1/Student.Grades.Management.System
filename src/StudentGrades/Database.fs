/// The student "database": an immutable Student list and pure functions over it.
/// Nothing here mutates the list.
module StudentGrades.Database

open StudentGrades.Domain

type Db = Student list

/// Finds a student by ID: Some student, or None if there is no such ID.
let tryFind (id: int) (db: Db) = db |> List.tryFind (fun s -> s.Id = id)

let exists (id: int) (db: Db) = db |> List.exists (fun s -> s.Id = id)

/// Next free ID (one more than the current maximum).
let nextId (db: Db) =
    match db with
    | [] -> 1
    | _ -> (db |> List.map (fun s -> s.Id) |> List.max) + 1

/// Sample data used the first time the application runs.
let sample: Db =
    let g subject score = { Subject = subject; Score = score }
    let st id name grades = { Id = id; Name = name; Grades = grades }

    [ st 1 "Farida Hany" [ g "Math" 95.0; g "Physics" 91.0; g "Programming" 98.0; g "English" 89.0 ]
      st 2 "Omar Khaled" [ g "Math" 78.0; g "Physics" 72.0; g "Programming" 85.0; g "English" 80.0 ]
      st 3 "Mariam Adel" [ g "Math" 88.0; g "Physics" 84.0; g "Programming" 90.0; g "English" 93.0 ]
      st 4 "Youssef Tarek" [ g "Math" 52.0; g "Physics" 47.0; g "Programming" 61.0; g "English" 58.0 ]
      st 5 "Nour Ahmed" [ g "Math" 67.0; g "Physics" 70.0; g "Programming" 74.0; g "English" 81.0 ]
      st 6 "Hassan Mostafa" [ g "Math" 40.0; g "Physics" 55.0; g "Programming" 49.0; g "English" 62.0 ]
      st 7 "Salma Ibrahim" [ g "Math" 99.0; g "Physics" 96.0; g "Programming" 94.0; g "English" 97.0 ]
      st 8 "Karim Samir" [ g "Math" 73.0; g "Physics" 66.0; g "Programming" 79.0; g "English" 70.0 ]
      st 9 "Laila Fathy" [ g "Math" 84.0; g "Physics" 79.0; g "Programming" 88.0; g "English" 76.0 ]
      st 10 "Ziad Walid" [ g "Math" 58.0; g "Physics" 63.0; g "Programming" 55.0; g "English" 60.0 ] ]
