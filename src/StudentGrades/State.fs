/// Application state (Model) for the MVU loop.
/// Other members add their pages, messages and the update function here.
module StudentGrades.State

open StudentGrades.Domain

/// A success or error message shown to the user.
type Notice = { Text: string; IsError: bool }

type Filter = All | Passing | Failing | Ungraded
type SortBy = ById | ByName | HighestFirst | LowestFirst

type Msg =
    | SetSearch of string
    | SetFilter of Filter
    | SetSort of SortBy
    | Select of int
    | OpenStudent of int

type Model =
    { Students: Student list
      Search: string
      Filter: Filter
      SortBy: SortBy
      SelectedId: int option
      Notice: Notice option }

/// Starting state: students loaded from the JSON file (or the sample data).
let init () =
    let students, loadError = Storage.load ()

    { Students = students
      Search = ""
      Filter = All
      SortBy = ById
      SelectedId = students |> List.tryHead |> Option.map (fun s -> s.Id)
      Notice = loadError |> Option.map (fun e -> { Text = e; IsError = true }) }

let info text = Some { Text = text; IsError = false }
let error text = Some { Text = text; IsError = true }

let visibleStudents model =
    let query = model.Search.Trim()
    let matches (student: Student) =
        student.Name.Contains(query, System.StringComparison.OrdinalIgnoreCase)
        || (string student.Id).Contains(query)

    let included student =
        match model.Filter, Statistics.average student with
        | All, _ | Ungraded, None -> true
        | Passing, Some score -> Rules.isPass score
        | Failing, Some score -> not (Rules.isPass score)
        | _ -> false

    let students = model.Students |> List.filter (fun s -> matches s && included s)
    match model.SortBy with
    | ById -> students |> List.sortBy (fun s -> s.Id)
    | ByName -> students |> List.sortBy (fun s -> s.Name.ToUpperInvariant())
    | HighestFirst -> students |> List.sortByDescending Statistics.average
    | LowestFirst ->
        // Keep ungraded students last in either direction.
        students |> List.sortBy (fun s -> Statistics.average s |> Option.defaultValue infinity)

let update msg model =
    match msg with
    | SetSearch text -> { model with Search = Option.ofObj text |> Option.defaultValue "" }
    | SetFilter filter -> { model with Filter = filter }
    | SetSort sort -> { model with SortBy = sort }
    | Select id -> { model with SelectedId = Some id }
    | OpenStudent id -> { model with SelectedId = Some id; Search = ""; Filter = All }
