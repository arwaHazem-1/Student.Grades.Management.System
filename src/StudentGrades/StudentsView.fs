/// Individual student averages and subject results.
module StudentGrades.StudentsView

open Avalonia
open Avalonia.Controls
open Avalonia.Layout
open Avalonia.Media
open Avalonia.FuncUI
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types
open StudentGrades.Domain
open StudentGrades.State

let private columns =
    [ "ID", "70", HorizontalAlignment.Left
      "STUDENT", "*", HorizontalAlignment.Left
      "SUBJECTS", "85", HorizontalAlignment.Center
      "AVERAGE", "90", HorizontalAlignment.Center
      "GRADE", "65", HorizontalAlignment.Center ]

let private chip label active onClick =
    UI.button (if active then [ "chip"; "active" ] else [ "chip" ]) label onClick

let private toolbar model dispatch =
    StackPanel.create
        [ StackPanel.spacing 10.0
          StackPanel.children
              [ TextBox.create
                    [ TextBox.watermark "Search by name or ID"
                      TextBox.text model.Search
                      TextBox.onTextChanged (SetSearch >> dispatch) ]
                WrapPanel.create
                    [ WrapPanel.children
                          [ for filter, label in [ All, "All"; Passing, "Passing"; Failing, "Failing"; Ungraded, "No grades" ] do
                                chip label (model.Filter = filter) (fun () -> dispatch (SetFilter filter)) ] ]
                WrapPanel.create
                    [ WrapPanel.children
                          [ TextBlock.create
                                [ TextBlock.text "Sort by"
                                  TextBlock.foreground UI.Colors.textMuted
                                  TextBlock.verticalAlignment VerticalAlignment.Center ]
                            for sort, label in [ ById, "ID"; ByName, "Name"; HighestFirst, "Highest first"; LowestFirst, "Lowest first" ] do
                                chip label (model.SortBy = sort) (fun () -> dispatch (SetSort sort)) ] ] ] ]

let private studentRow selected dispatch (student: Student) =
    let cell index (text: string) =
        let _, _, align = columns[index]
        TextBlock.create
            [ Grid.column index
              TextBlock.text text
              TextBlock.textTrimming TextTrimming.CharacterEllipsis
              TextBlock.horizontalAlignment align
              TextBlock.verticalAlignment VerticalAlignment.Center ]

    let widths = columns |> List.map (fun (_, width, _) -> width) |> String.concat ","
    Button.create
        [ Button.classes (if selected then [ "row"; "selected" ] else [ "row" ])
          // Sorting and filtering can reuse a row for a different student.
          Button.onClick ((fun _ -> dispatch (Select student.Id)), SubPatchOptions.OnChangeOf student.Id)
          Button.content (
              Grid.create
                  [ Grid.columnDefinitions widths
                    Grid.children
                        [ cell 0 (string student.Id)
                          cell 1 student.Name
                          cell 2 (string student.Grades.Length)
                          match Statistics.average student with
                          | None ->
                              cell 3 "—"
                              cell 4 "—"
                          | Some score ->
                              let letter = Rules.letter score
                              let fg, bg = UI.Colors.forLetter letter
                              cell 3 (sprintf "%.1f" score)
                              Border.create
                                  [ Grid.column 4
                                    Border.horizontalAlignment HorizontalAlignment.Center
                                    Border.child (UI.pill letter fg bg) ] ] ]
          ) ]

let private listPanel model dispatch (students: Student list) selectedId =
    UI.section "Students" (Some (sprintf "Showing %d of %d students" students.Length model.Students.Length))
        (StackPanel.create
            [ StackPanel.spacing 12.0
              StackPanel.children
                  [ toolbar model dispatch
                    UI.tableHeader columns
                    if List.isEmpty students then
                        TextBlock.create [ TextBlock.text "No students found." ]
                    for student in students do
                        studentRow (selectedId = Some student.Id) dispatch student ] ])

let private infoBox (label: string) (value: string) =
    Border.create
        [ Border.background UI.Colors.pageBg
          Border.cornerRadius 10.0
          Border.padding 12.0
          Border.child (
              StackPanel.create
                  [ StackPanel.spacing 4.0
                    StackPanel.children
                        [ TextBlock.create
                              [ TextBlock.text label
                                TextBlock.foreground UI.Colors.textMuted
                                TextBlock.fontSize 12.0 ]
                          TextBlock.create
                              [ TextBlock.text value
                                TextBlock.textWrapping TextWrapping.Wrap
                                TextBlock.fontWeight FontWeight.SemiBold ] ] ]
          ) ]

let private details model (student: Student) =
    let subject (grade: Grade) = sprintf "%s · %.1f" grade.Subject grade.Score
    let body : IView =
        match Statistics.average student with
        | None -> infoBox "Average and class rank" "No grades recorded yet"
        | Some score ->
            // Rank against the entire class, sharing a place for equal averages.
            let ranked = Statistics.ranking model.Students
            let higher = ranked |> List.takeWhile (fun summary -> summary.Average > score)
            StackPanel.create
                [ StackPanel.spacing 12.0
                  StackPanel.children
                      [ infoBox "Average" (sprintf "%.1f / 100 · %s" score (Rules.letter score))
                        infoBox "Class rank" (sprintf "%d of %d" (higher.Length + 1) ranked.Length)
                        match Statistics.bestGrade student, Statistics.worstGrade student with
                        | Some best, Some worst ->
                            infoBox "Best subject" (subject best)
                            infoBox "Weakest subject" (subject worst)
                        | _ -> ()
                        for grade in student.Grades do
                            let color, _ = UI.Colors.forLetter (Rules.letter grade.Score)
                            TextBlock.create [ TextBlock.text (subject grade); TextBlock.textWrapping TextWrapping.Wrap ]
                            UI.bar grade.Score 100.0 color 8.0 ] ]
    UI.section student.Name (Some (sprintf "Student ID %d" student.Id)) body

let view model dispatch : IView =
    let students = visibleStudents model
    let selected =
        model.SelectedId
        |> Option.bind (fun id -> Database.tryFind id students)
        |> Option.orElseWith (fun () -> List.tryHead students)

    Grid.create
        [ Grid.margin 20.0
          Grid.columnDefinitions "3*,20,2*"
          Grid.children
              [ listPanel model dispatch students (selected |> Option.map (fun s -> s.Id))
                Border.create
                    [ Grid.column 2
                      Border.child (
                          match selected with
                          | Some student -> details model student
                          | None -> UI.card 20.0 (TextBlock.create [ TextBlock.text "No student selected." ])
                      ) ] ] ]
