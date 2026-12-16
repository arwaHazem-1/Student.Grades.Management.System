/// Grade statistics — Highest and lowest grades slice.
/// Owner of this part: Ahmed Tamer (Member #7)
///
/// Integration note:
/// - Member #5 (Ibrahim) adds: mean, average, bestGrade, worstGrade, StudentSummary, ranking
/// - Member #6 (Seif) adds: median, stdDev, percent, SubjectStats, subjectStats, ClassStats, classStats
/// - Member #1 (Arwa) adds: GroupStats, groupStats
module StudentGrades.Statistics

open StudentGrades.Domain

/// An empty list has no mean. A recorded zero still counts.
let mean (scores: float list) =
    match scores with
    | [] -> None
    | _ -> Some (List.average scores)

let average (student: Student) =
    student.Grades |> List.map (fun grade -> grade.Score) |> mean

let bestGrade (student: Student) =
    match student.Grades with
    | [] -> None
    | grades -> Some (List.maxBy (fun grade -> grade.Score) grades)

let worstGrade (student: Student) =
    match student.Grades with
    | [] -> None
    | grades -> Some (List.minBy (fun grade -> grade.Score) grades)

type StudentSummary =
    { Student: Student
      Average: float
      Letter: string }

/// Only students with grades participate in the ranking.
let ranking students =
    students
    |> List.choose (fun student ->
        average student
        |> Option.map (fun score ->
            { Student = student
              Average = score
              Letter = Rules.letter score }))
    |> List.sortByDescending (fun summary -> summary.Average)

/// A single grade paired with the student who earned it.
type GradeEntry =
    { StudentId: int
      StudentName: string
      Subject: string
      Score: float }

/// Flattens every student's Grades list into one list of GradeEntry records.
let allGrades (students: Student list) : GradeEntry list =
    students
    |> List.collect (fun s ->
        s.Grades
        |> List.map (fun g ->
            { StudentId = s.Id
              StudentName = s.Name
              Subject = g.Subject
              Score = g.Score }))

/// Highest single grade across all students (None when no grades exist).
let highestGrade (entries: GradeEntry list) : GradeEntry option =
    match entries with
    | [] -> None
    | _ -> Some(entries |> List.maxBy (fun e -> e.Score))

/// Lowest single grade across all students (None when no grades exist).
let lowestGrade (entries: GradeEntry list) : GradeEntry option =
    match entries with
    | [] -> None
    | _ -> Some(entries |> List.minBy (fun e -> e.Score))

/// Student with the highest average from a descending-sorted ranking list.
let topStudent (ranked: 'a list) : 'a option = List.tryHead ranked

/// Student with the lowest average from a descending-sorted ranking list.
let bottomStudent (ranked: 'a list) : 'a option = List.tryLast ranked

// ---------------------------------------------------------------------------
// Integration snippet for ClassStats / classStats (once Seif & Ibrahim merge):
//
// Inside `type ClassStats`:
//     HighestGrade: GradeEntry option
//     LowestGrade: GradeEntry option
//     TopStudent: StudentSummary option
//     BottomStudent: StudentSummary option
//
// Inside `let classStats (students: Student list)`:
//     let entries = allGrades students
//     let ranked = ranking students
//     ...
//     HighestGrade = highestGrade entries
//     LowestGrade = lowestGrade entries
//     TopStudent = topStudent ranked
//     BottomStudent = bottomStudent ranked
// ---------------------------------------------------------------------------
