/// Reports view — Highest/lowest grade and average summary rows for statsCard.
/// Owner of this part: Ahmed Tamer (Member #7)
///
/// Integration note:
/// - Member #6 (Seif) creates keyValue, statsCard, subjectsTable, rankingTable, view.
/// - Member #1 (Arwa) adds groupsTable ("Compare by ...").
/// - Inside statsCard, yield the 5 rows produced by `highestLowestRows`.
module StudentGrades.ReportsView

open System.Globalization
open Avalonia
open Avalonia.Controls
open Avalonia.Layout
open Avalonia.Media
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types
open StudentGrades.Statistics

let private fmt (x: float) = x.ToString("0.0", CultureInfo.InvariantCulture)

/// Single label/value row matching statsCard styling.
let private statRow (label: string) (value: string) : IView =
    Border.create
        [ Border.borderBrush UI.Colors.border
          Border.borderThickness (Thickness(0.0, 0.0, 0.0, 1.0))
          Border.padding (Thickness(0.0, 8.0))
          Border.child (
              DockPanel.create
                  [ DockPanel.lastChildFill true
                    DockPanel.children
                        [ TextBlock.create
                              [ DockPanel.dock Dock.Right
                                TextBlock.text value
                                TextBlock.fontSize 13.0
                                TextBlock.fontWeight FontWeight.SemiBold
                                TextBlock.foreground UI.Colors.text ]
                          TextBlock.create
                              [ TextBlock.text label
                                TextBlock.fontSize 13.0
                                TextBlock.foreground UI.Colors.textMuted ] ] ]
          ) ]

/// Builds the 5 highest/lowest summary rows for `statsCard`:
///   - "Highest grade"
///   - "Lowest grade"
///   - "Highest average"
///   - "Lowest average"
///   - "Average range"
///
/// Once ClassStats is merged, call with:
///   highestLowestRows
///       stats.HighestGrade
///       stats.LowestGrade
///       (stats.TopStudent |> Option.map (fun r -> r.Student.Name, r.Average))
///       (stats.BottomStudent |> Option.map (fun r -> r.Student.Name, r.Average))
let highestLowestRows
    (highest: GradeEntry option)
    (lowest: GradeEntry option)
    (topStudent: (string * float) option)
    (bottomStudent: (string * float) option)
    : IView list =
    let formatGrade =
        function
        | Some e -> sprintf "%s (%s – %s)" (fmt e.Score) e.StudentName e.Subject
        | None -> "—"

    let formatStudent =
        function
        | Some (name, avg) -> sprintf "%s (%s)" (fmt avg) name
        | None -> "—"

    let averageRange =
        match topStudent, bottomStudent with
        | Some (_, hi), Some (_, lo) -> sprintf "%s pts" (fmt (hi - lo))
        | _ -> "—"

    [ statRow "Highest grade" (formatGrade highest)
      statRow "Lowest grade" (formatGrade lowest)
      statRow "Highest average" (formatStudent topStudent)
      statRow "Lowest average" (formatStudent bottomStudent)
      statRow "Average range" averageRange ]
