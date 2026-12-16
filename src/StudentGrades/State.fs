/// Application state (Model), navigation messages (Msg) and pure update function (MVU).
/// Base Model/init/info/error: Jana Khalil; Page/GoTo/DismissNotice/update: Ahmed Tamer.
module StudentGrades.State

open StudentGrades.Domain

type Page =
    | Dashboard
    | Students
    | Reports

/// A success or error message shown to the user.
type Notice = { Text: string; IsError: bool }

type Model =
    { Students: Student list
      Page: Page
      Notice: Notice option }

type Msg =
    | GoTo of Page
    | DismissNotice

/// Starting state: students loaded from the JSON file (or the sample data).
let init () =
    let students, loadError = Storage.load ()

    { Students = students
      Page = Dashboard
      Notice = loadError |> Option.map (fun e -> { Text = e; IsError = true }) }

let info text = Some { Text = text; IsError = false }
let error text = Some { Text = text; IsError = true }

/// Pure MVU update function.
let update (msg: Msg) (model: Model) : Model =
    match msg with
    | GoTo page -> { model with Page = page }
    | DismissNotice -> { model with Notice = None }
