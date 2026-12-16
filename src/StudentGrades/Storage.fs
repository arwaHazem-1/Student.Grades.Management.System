/// Saving / loading the student database as a JSON file.
module StudentGrades.Storage

open System
open System.IO
open System.Text.Json
open System.Threading.Tasks
open StudentGrades.Domain

// System.Text.Json cannot read F# lists directly, so we use simple DTOs with arrays.
type GradeDto = { Subject: string; Score: float }

type StudentDto =
    { Id: int
      Name: string
      Grades: GradeDto[] }

let private orEmpty (s: string) = if isNull s then "" else s

let private toDto (s: Student) : StudentDto =
    { Id = s.Id
      Name = s.Name
      Grades = s.Grades |> List.map (fun g -> { GradeDto.Subject = g.Subject; Score = g.Score }) |> List.toArray }

let private ofDto (d: StudentDto) : Student =
    { Id = d.Id
      Name = orEmpty d.Name
      Grades =
        (if isNull d.Grades then [] else List.ofArray d.Grades)
        |> List.map (fun g -> { Grade.Subject = orEmpty g.Subject; Score = g.Score }) }

let private options = JsonSerializerOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)

/// Folder where data is kept: ./data in the folder the app is started from,
/// or Application Support/StudentGrades when launched as a packaged macOS .app.
let dataFolder =
    let dir =
        if AppContext.BaseDirectory.Contains ".app/" then
            Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.LocalApplicationData, "StudentGrades")
        else
            Path.Combine(Directory.GetCurrentDirectory(), "data")

    Directory.CreateDirectory dir |> ignore
    dir

let dataFile = Path.Combine(dataFolder, "students.json")

/// Writes all students to the JSON file.
let save (students: Student list) : Result<unit, string> =
    try
        let json = JsonSerializer.Serialize(students |> List.map toDto |> List.toArray, options)
        File.WriteAllText(dataFile, json)
        Ok()
    with ex ->
        Error ex.Message

/// Same as save, but writes the file without blocking (task computation expression).
let saveAsync (students: Student list) : Task<Result<unit, string>> =
    task {
        try
            let json = JsonSerializer.Serialize(students |> List.map toDto |> List.toArray, options)
            do! File.WriteAllTextAsync(dataFile, json)
            return Ok()
        with ex ->
            return Error ex.Message
    }

/// Loads the saved database; on first run creates it from the sample data.
/// Returns the students and an optional error message.
let load () : Student list * string option =
    try
        if File.Exists dataFile then
            let dtos = JsonSerializer.Deserialize<StudentDto[]>(File.ReadAllText dataFile, options)
            (if isNull dtos then [] else dtos |> Array.map ofDto |> List.ofArray), None
        else
            save Database.sample |> ignore
            Database.sample, None
    with ex ->
        Database.sample, Some(sprintf "Could not read %s (%s). Sample data loaded instead." dataFile ex.Message)
