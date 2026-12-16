/// Application shell: sidebar navigation, top header, notice banner and main layout.
/// Owner (base file): Ahmed Tamer (Member #7)
module StudentGrades.Shell

open Avalonia
open Avalonia.Controls
open Avalonia.Layout
open Avalonia.Media
open Avalonia.FuncUI.DSL
open Avalonia.FuncUI.Types
open StudentGrades.State

/// Sidebar navigation button that highlights when its page is active.
let navButton (label: string) (target: Page) (current: Page) (dispatch: Msg -> unit) : IView =
    let classes = if current = target then [ "nav"; "active" ] else [ "nav" ]

    Button.create
        [ Button.classes classes
          Button.content label
          Button.onClick (fun _ -> dispatch (GoTo target)) ]

/// Left navigation rail with app branding and page links.
let sidebar (model: Model) (dispatch: Msg -> unit) : IView =
    Border.create
        [ DockPanel.dock Dock.Left
          Border.width 240.0
          Border.background UI.Colors.sidebarBg
          Border.padding (Thickness(16.0, 22.0))
          Border.child (
              DockPanel.create
                  [ DockPanel.lastChildFill true
                    DockPanel.children
                        [ // TODO (Antonious): add user card + Sign out button docked at Dock.Bottom
                          StackPanel.create
                              [ StackPanel.spacing 6.0
                                StackPanel.children
                                    [ StackPanel.create
                                          [ StackPanel.margin (Thickness(8.0, 0.0, 0.0, 20.0))
                                            StackPanel.spacing 2.0
                                            StackPanel.children
                                                [ TextBlock.create
                                                      [ TextBlock.text "Student Grades"
                                                        TextBlock.fontSize 18.0
                                                        TextBlock.fontWeight FontWeight.Bold
                                                        TextBlock.foreground "#FFFFFF" ]
                                                  TextBlock.create
                                                      [ TextBlock.text "Management System"
                                                        TextBlock.fontSize 12.0
                                                        TextBlock.foreground UI.Colors.sidebarMuted ] ] ]
                                      navButton "Dashboard" Dashboard model.Page dispatch
                                      navButton "Students" Students model.Page dispatch
                                      navButton "Reports" Reports model.Page dispatch
                                      // TODO (Arwa): add "ADMIN -> Audit Log" navButton when user is Admin
                                      ] ] ] ]
          ) ]

/// Top page header showing the active page title, subtitle and action area.
let header (model: Model) (_dispatch: Msg -> unit) : IView =
    let title, subtitle =
        match model.Page with
        | Dashboard -> "Dashboard", "Class overview and top/lowest performance"
        | Students -> "Students", "Browse, search and manage student records"
        | Reports -> "Reports", "Full class statistics, subjects and rankings"

    // TODO (Arwa): append "showing Department: ..." to subtitle when a group filter is active

    Border.create
        [ DockPanel.dock Dock.Top
          Border.background UI.Colors.cardBg
          Border.borderBrush UI.Colors.border
          Border.borderThickness (Thickness(0.0, 0.0, 0.0, 1.0))
          Border.padding (Thickness(28.0, 18.0))
          Border.child (
              DockPanel.create
                  [ DockPanel.lastChildFill true
                    DockPanel.children
                        [ StackPanel.create
                              [ DockPanel.dock Dock.Right
                                StackPanel.orientation Orientation.Horizontal
                                StackPanel.spacing 10.0
                                StackPanel.verticalAlignment VerticalAlignment.Center
                                StackPanel.children
                                    [ // TODO (Antonious): role badge ("ADMIN · FULL ACCESS" / "VIEWER · READ-ONLY")
                                      // TODO (Mohraeel): "+ Add student" button
                                      // TODO (Seif): "Export CSV" button on Reports page
                                      ] ]
                          StackPanel.create
                              [ StackPanel.spacing 2.0
                                StackPanel.children
                                    [ TextBlock.create
                                          [ TextBlock.text title
                                            TextBlock.fontSize 22.0
                                            TextBlock.fontWeight FontWeight.Bold
                                            TextBlock.foreground UI.Colors.text ]
                                      TextBlock.create
                                          [ TextBlock.text subtitle
                                            TextBlock.fontSize 13.0
                                            TextBlock.foreground UI.Colors.textMuted ] ] ] ] ]
          ) ]

/// Dismissible notification banner for success (info) or error messages.
let noticeBar (notice: Notice option) (dispatch: Msg -> unit) : IView =
    match notice with
    | None ->
        Border.create [ Border.isVisible false ]
    | Some n ->
        let bg, fg, borderColor =
            if n.IsError then UI.Colors.dangerBg, UI.Colors.danger, "#FCA5A5"
            else UI.Colors.successBg, UI.Colors.success, "#86EFAC"

        Border.create
            [ DockPanel.dock Dock.Top
              Border.background bg
              Border.borderBrush borderColor
              Border.borderThickness 1.0
              Border.cornerRadius 10.0
              Border.margin (Thickness(28.0, 16.0, 28.0, 0.0))
              Border.padding (Thickness(14.0, 10.0))
              Border.child (
                  DockPanel.create
                      [ DockPanel.lastChildFill true
                        DockPanel.children
                            [ UI.button [ "icon" ] "✕" (fun () -> dispatch DismissNotice)
                              |> fun btn ->
                                  Border.create
                                      [ DockPanel.dock Dock.Right
                                        Border.child btn ]
                              TextBlock.create
                                  [ TextBlock.text n.Text
                                    TextBlock.foreground fg
                                    TextBlock.fontSize 13.0
                                    TextBlock.fontWeight FontWeight.Medium
                                    TextBlock.verticalAlignment VerticalAlignment.Center
                                    TextBlock.textWrapping TextWrapping.Wrap ] ] ]
              ) ]

let private placeholderPage (name: string) : IView =
    UI.card
        24.0
        (TextBlock.create
            [ TextBlock.text (sprintf "%s view will be connected here." name)
              TextBlock.fontSize 14.0
              TextBlock.foreground UI.Colors.textMuted ])

/// Root application view: sidebar + header + notice bar + active page.
let view (model: Model) (dispatch: Msg -> unit) : IView =
    // TODO (Antonious): if model.Session.IsNone then LoginView.view model dispatch else ...
    let pageContent : IView =
        match model.Page with
        | Dashboard -> placeholderPage "Dashboard" // TODO (Seif): DashboardView.view model dispatch
        | Students -> placeholderPage "Students"   // TODO (Ibrahim): StudentsView.view model dispatch
        | Reports -> placeholderPage "Reports"     // TODO (Seif): ReportsView.view model dispatch

    DockPanel.create
        [ DockPanel.background UI.Colors.pageBg
          DockPanel.lastChildFill true
          DockPanel.children
              [ sidebar model dispatch
                DockPanel.create
                    [ DockPanel.lastChildFill true
                      DockPanel.children
                          [ header model dispatch
                            // TODO (Arwa): groupBar model dispatch
                            noticeBar model.Notice dispatch
                            ScrollViewer.create
                                [ ScrollViewer.content (
                                      Border.create
                                          [ Border.padding 28.0
                                            Border.child pageContent ]
                                  ) ] ] ] ] ]
