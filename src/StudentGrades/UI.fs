/// Shared colour palette and reusable Avalonia.FuncUI view helpers.
/// Owner: Ahmed Tamer (Member #7)
module StudentGrades.UI

open Avalonia
open Avalonia.Controls
open Avalonia.Layout
open Avalonia.Media
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types

// ---------------------------------------------------------------------------
// Colour palette
// ---------------------------------------------------------------------------

module Colors =
    let primary = "#4F46E5"
    let primaryLight = "#EEF2FF"
    let sidebarBg = "#1E1B4B"
    let sidebarMuted = "#A5B4FC"
    let pageBg = "#F3F4F6"
    let cardBg = "#FFFFFF"
    let border = "#E5E7EB"
    let text = "#111827"
    let textMuted = "#6B7280"

    let success = "#16A34A"
    let successBg = "#DCFCE7"
    let danger = "#DC2626"
    let dangerBg = "#FEE2E2"
    let warning = "#D97706"
    let warningBg = "#FEF3C7"
    let info = "#2563EB"
    let infoBg = "#DBEAFE"

    /// Foreground and background colours for a letter grade pill.
    let forLetter (letter: string) : string * string =
        match letter with
        | "A" -> success, successBg
        | "B" -> info, infoBg
        | "C" -> primary, primaryLight
        | "D" -> warning, warningBg
        | _ -> danger, dangerBg

// ---------------------------------------------------------------------------
// Reusable UI helpers
// ---------------------------------------------------------------------------

/// White rounded card container with subtle border and padding.
let card (padding: float) (child: IView) : IView =
    Border.create
        [ Border.background Colors.cardBg
          Border.borderBrush Colors.border
          Border.borderThickness 1.0
          Border.cornerRadius 14.0
          Border.padding padding
          Border.child child ]

/// Card with a bold section title above its content.
let section (title: string) (subtitle: string option) (body: IView) : IView =
    card
        20.0
        (StackPanel.create
            [ StackPanel.spacing 12.0
              StackPanel.children
                  [ StackPanel.create
                        [ StackPanel.spacing 2.0
                          StackPanel.children
                              [ TextBlock.create
                                    [ TextBlock.text title
                                      TextBlock.fontSize 16.0
                                      TextBlock.fontWeight FontWeight.SemiBold
                                      TextBlock.foreground Colors.text ]
                                match subtitle with
                                | Some s ->
                                    TextBlock.create
                                        [ TextBlock.text s
                                          TextBlock.fontSize 12.0
                                          TextBlock.foreground Colors.textMuted ]
                                | None -> () ] ]
                    body ] ])

/// Small rounded badge / pill (used for letter grades, Pass/Fail, roles).
let pill (text: string) (fg: string) (bg: string) : IView =
    Border.create
        [ Border.background bg
          Border.cornerRadius 999.0
          Border.padding (Thickness(10.0, 3.0))
          Border.verticalAlignment VerticalAlignment.Center
          Border.horizontalAlignment HorizontalAlignment.Left
          Border.child (
              TextBlock.create
                  [ TextBlock.text text
                    TextBlock.fontSize 12.0
                    TextBlock.fontWeight FontWeight.SemiBold
                    TextBlock.foreground fg ]
          ) ]

/// Horizontal progress / score bar (value is clamped to 0..maxValue).
let bar (value: float) (maxValue: float) (fillColor: string) (height: float) : IView =
    let ratio =
        if maxValue <= 0.0 then 0.0
        else max 0.0 (min 1.0 (value / maxValue))

    let filledStars = max 0.0001 ratio
    let emptyStars = max 0.0001 (1.0 - ratio)

    Border.create
        [ Border.background "#E5E7EB"
          Border.cornerRadius (height / 2.0)
          Border.height height
          Border.clipToBounds true
          Border.child (
              Grid.create
                  [ Grid.columnDefinitions (sprintf "%f*,%f*" filledStars emptyStars)
                    Grid.children
                        [ if ratio > 0.0 then
                              Border.create
                                  [ Grid.column 0
                                    Border.background fillColor
                                    Border.cornerRadius (height / 2.0) ] ] ]
          ) ]

/// Styled button wired to the button classes defined in Program.fs
/// (e.g. "primary", "ghost", "danger", "danger-outline", "link", "icon").
let button (classes: string list) (label: string) (onClick: unit -> unit) : IView =
    Button.create
        [ Button.classes classes
          Button.content label
          Button.onClick (fun _ -> onClick ()) ]

/// Formatted column header row for tables.
let tableHeader (columns: (string * string * HorizontalAlignment) list) : IView =
    let colDefs =
        columns |> List.map (fun (_, width, _) -> width) |> String.concat ","

    Border.create
        [ Border.borderBrush Colors.border
          Border.borderThickness (Thickness(0.0, 0.0, 0.0, 1.0))
          Border.padding (Thickness(12.0, 8.0))
          Border.margin (Thickness(0.0, 0.0, 0.0, 4.0))
          Border.child (
              Grid.create
                  [ Grid.columnDefinitions colDefs
                    Grid.children
                        [ for i, (title, _, align) in List.indexed columns do
                              TextBlock.create
                                  [ Grid.column i
                                    TextBlock.text title
                                    TextBlock.fontSize 11.0
                                    TextBlock.fontWeight FontWeight.SemiBold
                                    TextBlock.foreground Colors.textMuted
                                    TextBlock.horizontalAlignment align ] ] ]
          ) ]
