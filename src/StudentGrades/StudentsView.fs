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
// ---------------------------------------------------------------------------
// Add / edit form (Admin only)
// --------------------------------------------------------------------------


let private editorView (students: Student list) (ed: Editor) dispatch : IView =
    let adding = ed.Mode = Adding

    /// A text field for one grouping, with quick-pick chips of the groups that already exist.
    let groupField (by: GroupBy) (value: string) (hint: string) : IView =
        let existing =
            Group.values by students
            |> List.filter (fun v -> v <> Group.Unassigned && v <> value.Trim())
            |> List.truncate 4

        StackPanel.create
            [ StackPanel.spacing 4.0
              StackPanel.children
                  [ TextBlock.create
                        [ TextBlock.text (Group.name by)
                          TextBlock.fontSize 13.0
                          TextBlock.fontWeight FontWeight.SemiBold
                          TextBlock.foreground Palette.text ]
                    TextBox.create
                        [ TextBox.text value
                          TextBox.watermark hint
                          TextBox.onTextChanged ((fun t -> dispatch (SetEditorGroup(by, t))), SubPatchOptions.Always) ]
                    WrapPanel.create
                        [ WrapPanel.children
                              [ for v in existing ->
                                    button [ "chip" ] v (fun () -> dispatch (SetEditorGroup(by, v))) ] ] ] ]

    let fieldLabel (s: string) =
        TextBlock.create
            [ TextBlock.text s
              TextBlock.fontSize 13.0
              TextBlock.fontWeight FontWeight.SemiBold
              TextBlock.foreground Palette.text
              TextBlock.margin (0.0, 0.0, 0.0, 6.0) ]

    StackPanel.create
        [ StackPanel.spacing 14.0
          StackPanel.children
              [ StackPanel.create
                    [ StackPanel.spacing 2.0
                      StackPanel.children
                          [ text 20.0 FontWeight.Bold Palette.text (if adding then "Add new student" else "Edit student")
                            label (if adding then "Fill in the details and the grades (0 – 100)." else "Update the name, groups or grades.") ] ]
                Grid.create
                    [ Grid.columnDefinitions "90,12,*"
                      Grid.children
                          [ StackPanel.create
                                [ Grid.column 0
                                  StackPanel.children
                                      [ fieldLabel "ID"
                                        TextBox.create
                                            [ TextBox.text ed.IdText
                                              TextBox.isEnabled adding
                                              TextBox.onTextChanged ((fun t -> dispatch (SetEditorId t)), SubPatchOptions.Always) ] ] ]
                            StackPanel.create
                                [ Grid.column 2
                                  StackPanel.children
                                      [ fieldLabel "Full name"
                                        TextBox.create
                                            [ TextBox.text ed.Name
                                              TextBox.watermark "e.g. Sara Mohamed"
                                              TextBox.onTextChanged ((fun t -> dispatch (SetEditorName t)), SubPatchOptions.Always) ] ] ] ] ]
                groupField ByDepartment ed.Department "e.g. Computer Science"
                Grid.create
                    [ Grid.columnDefinitions "*,12,*"
                      Grid.children
                          [ ContentControl.create
                                [ Grid.column 0
                                  ContentControl.content (groupField ByClass ed.ClassName "e.g. Section A") ]
                            ContentControl.create
                                [ Grid.column 2
                                  ContentControl.content (groupField BySemester ed.Semester "e.g. Fall 2026") ] ] ]
                DockPanel.create
                    [ DockPanel.children
                          [ Button.create
                                [ DockPanel.dock Dock.Right
                                  Button.classes [ "link" ]
                                  Button.content "+ Add subject"
                                  Button.onClick ((fun _ -> dispatch AddRow), SubPatchOptions.Always) ]
                            text 15.0 FontWeight.SemiBold Palette.text "Grades" ] ]
                (match ed.Rows with
                 | [] -> empty "No subjects. Click “+ Add subject”."
                 | rows ->
                     iv <| StackPanel.create
                         [ StackPanel.spacing 8.0
                           StackPanel.children
                               [ for i, r in List.indexed rows ->
                                     Grid.create
                                         [ Grid.columnDefinitions "*,8,90,8,36"
                                           Grid.children
                                               [ TextBox.create
                                                     [ Grid.column 0
                                                       TextBox.text r.Subject
                                                       TextBox.watermark "Subject"
                                                       TextBox.onTextChanged ((fun t -> dispatch (SetRowSubject(i, t))), SubPatchOptions.Always) ]
                                                 TextBox.create
                                                     [ Grid.column 2
                                                       TextBox.text r.Score
                                                       TextBox.watermark "Score"
                                                       TextBox.onTextChanged ((fun t -> dispatch (SetRowScore(i, t))), SubPatchOptions.Always) ]
                                                 Button.create
                                                     [ Grid.column 4
                                                       Button.classes [ "icon" ]
                                                       Button.content "✕"
                                                       ToolTip.tip "Remove this subject"
                                                       Button.onClick ((fun _ -> dispatch (RemoveRow i)), SubPatchOptions.Always) ] ] ] ] ])
                match ed.Errors with
                | [] -> ()
                | errors ->
                    Border.create
                        [ Border.background Palette.dangerSoft
                          Border.cornerRadius 10.0
                          Border.padding 12.0
                          Border.child (
                              StackPanel.create
                                  [ StackPanel.spacing 4.0
                                    StackPanel.children
                                        [ for e in errors ->
                                              TextBlock.create
                                                  [ TextBlock.text ("• " + e)
                                                    TextBlock.foreground "#991B1B"
                                                    TextBlock.textWrapping TextWrapping.Wrap ] ] ]
                          ) ]
                StackPanel.create
                    [ StackPanel.orientation Orientation.Horizontal
                      StackPanel.spacing 8.0
                      StackPanel.children
                          [ button [ "primary" ] (if adding then "Add student" else "Save changes") (fun () -> dispatch SaveEditor)
                            button [ "ghost" ] "Cancel" (fun () -> dispatch CancelEditor) ] ] ] ]

let view (model: Model) (dispatch: Msg -> unit) : IView =
    let canEdit = model.Session |> Option.exists (fun s -> Role.canEdit s.Role)

    let right: IView =
        match model.Editor, model.SelectedId |> Option.bind (fun id -> Database.tryFind id model.Students) with
        | Some ed, _ when canEdit -> editorView model.Students ed dispatch
        | _, Some s -> details model canEdit s dispatch
        | _ -> empty "Select a student to see their grades."

    Grid.create
        [ Grid.columnDefinitions "*,430"
          Grid.children
              [ ContentControl.create [ Grid.column 0; ContentControl.content (listPanel model canEdit dispatch) ]
                ContentControl.create
                    [ Grid.column 1
                      ContentControl.content (card 22.0 (ScrollViewer.create [ ScrollViewer.content right ])) ] ] ]
