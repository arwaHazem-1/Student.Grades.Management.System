/// Application state (Model) for the MVU loop.
/// Other members add their pages, messages and the update function here.
module StudentGrades.State

open StudentGrades.Domain

/// A success or error message shown to the user.
type Notice = { Text: string; IsError: bool }

type Model =
    { Students: Student list
      Notice: Notice option }

/// Starting state: students loaded from the JSON file (or the sample data).
let init () =
    let students, loadError = Storage.load ()

    { Students = students
      Notice = loadError |> Option.map (fun e -> { Text = e; IsError = true }) }

let info text = Some { Text = text; IsError = false }
let error text = Some { Text = text; IsError = true }
