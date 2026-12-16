/// Core data types of the Student Grades Management System.
module StudentGrades.Domain

/// A single grade a student earned in one subject (score is out of 100).
type Grade = { Subject: string; Score: float }

/// A student record: ID, name and the list of grades.
/// Records are immutable: a change always creates a new record.
type Student =
    { Id: int
      Name: string
      Grades: Grade list }

module Rules =
    let PassMark = 60.0
    let letters = [ "A"; "B"; "C"; "D"; "F" ]

    let isPass score = score >= PassMark

    let letter score =
        if score >= 90.0 then "A"
        elif score >= 80.0 then "B"
        elif score >= 70.0 then "C"
        elif isPass score then "D"
        else "F"
