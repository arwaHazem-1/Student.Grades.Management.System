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
