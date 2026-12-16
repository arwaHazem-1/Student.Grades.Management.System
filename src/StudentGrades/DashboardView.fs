/// Dashboard view — Highest / lowest grade and top / bottom student cards.
/// Owner of this part: Ahmed Tamer (Member #7)
///
/// Integration note:
/// - Member #6 (Seif) creates statCard, passFailCard, distributionCard, subjectsCard, topStudentsCard, view
///   and places gradeCard / studentCard in the Dashboard KPI row.
module StudentGrades.DashboardView

open System.Globalization
open Avalonia
open Avalonia.Controls
open Avalonia.Layout
open Avalonia.Media
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types
open StudentGrades.Statistics

let private fmt (x: float) = x.ToString("0.0", CultureInfo.InvariantCulture)

/// Clickable KPI card displaying either the Highest grade or Lowest grade.
/// Pass `(fun id -> dispatch (OpenStudent id))` once OpenStudent is added in State.fs.
let gradeCard (title: string) (accent: string) (entry: GradeEntry option) (onSelectStudent: int -> unit) : IView =
    let body : IView =
        match entry with
        | Some e ->
            StackPanel.create
                [ StackPanel.spacing 4.0
                  StackPanel.children
                      [ TextBlock.create
                            [ TextBlock.text title
                              TextBlock.fontSize 12.0
                              TextBlock.fontWeight FontWeight.SemiBold
                              TextBlock.foreground UI.Colors.textMuted ]
                        TextBlock.create
                            [ TextBlock.text (fmt e.Score)
                              TextBlock.fontSize 28.0
                              TextBlock.fontWeight FontWeight.Bold
                              TextBlock.foreground accent ]
                        TextBlock.create
                            [ TextBlock.text (sprintf "%s · %s" e.StudentName e.Subject)
                              TextBlock.fontSize 12.0
                              TextBlock.foreground UI.Colors.textMuted
                              TextBlock.textTrimming TextTrimming.CharacterEllipsis ] ] ]
        | None ->
            StackPanel.create
                [ StackPanel.spacing 4.0
                  StackPanel.children
                      [ TextBlock.create
                            [ TextBlock.text title
                              TextBlock.fontSize 12.0
                              TextBlock.fontWeight FontWeight.SemiBold
                              TextBlock.foreground UI.Colors.textMuted ]
                        TextBlock.create
                            [ TextBlock.text "—"
                              TextBlock.fontSize 28.0
                              TextBlock.fontWeight FontWeight.Bold
                              TextBlock.foreground UI.Colors.textMuted ]
                        TextBlock.create
                            [ TextBlock.text "No grades recorded yet"
                              TextBlock.fontSize 12.0
                              TextBlock.foreground UI.Colors.textMuted ] ] ]

    let content = UI.card 18.0 body

    match entry with
    | Some e ->
        Button.create
            [ Button.classes [ "tile" ]
              Button.content content
              Button.onClick (fun _ -> onSelectStudent e.StudentId) ]
    | None -> content

/// Clickable KPI card displaying either the Top student or Lowest-average student.
/// Once StudentSummary is merged, call with:
///   summary |> Option.map (fun r -> r.Student.Id, r.Student.Name, r.Average, r.Letter)
let studentCard
    (title: string)
    (accent: string)
    (student: (int * string * float * string) option)
    (onSelectStudent: int -> unit)
    : IView =
    let body : IView =
        match student with
        | Some (_, name, avg, letter) ->
            let pillFg, pillBg = UI.Colors.forLetter letter

            StackPanel.create
                [ StackPanel.spacing 6.0
                  StackPanel.children
                      [ TextBlock.create
                            [ TextBlock.text title
                              TextBlock.fontSize 12.0
                              TextBlock.fontWeight FontWeight.SemiBold
                              TextBlock.foreground UI.Colors.textMuted ]
                        StackPanel.create
                            [ StackPanel.orientation Orientation.Horizontal
                              StackPanel.spacing 8.0
                              StackPanel.verticalAlignment VerticalAlignment.Center
                              StackPanel.children
                                  [ TextBlock.create
                                        [ TextBlock.text (fmt avg)
                                          TextBlock.fontSize 28.0
                                          TextBlock.fontWeight FontWeight.Bold
                                          TextBlock.foreground accent ]
                                    UI.pill letter pillFg pillBg ] ]
                        TextBlock.create
                            [ TextBlock.text name
                              TextBlock.fontSize 12.0
                              TextBlock.foreground UI.Colors.textMuted
                              TextBlock.textTrimming TextTrimming.CharacterEllipsis ] ] ]
        | None ->
            StackPanel.create
                [ StackPanel.spacing 4.0
                  StackPanel.children
                      [ TextBlock.create
                            [ TextBlock.text title
                              TextBlock.fontSize 12.0
                              TextBlock.fontWeight FontWeight.SemiBold
                              TextBlock.foreground UI.Colors.textMuted ]
                        TextBlock.create
                            [ TextBlock.text "—"
                              TextBlock.fontSize 28.0
                              TextBlock.fontWeight FontWeight.Bold
                              TextBlock.foreground UI.Colors.textMuted ]
                        TextBlock.create
                            [ TextBlock.text "No graded students yet"
                              TextBlock.fontSize 12.0
                              TextBlock.foreground UI.Colors.textMuted ] ] ]

    let content = UI.card 18.0 body

    match student with
    | Some (studentId, _, _, _) ->
        Button.create
            [ Button.classes [ "tile" ]
              Button.content content
              Button.onClick (fun _ -> onSelectStudent studentId) ]
    | None -> content
