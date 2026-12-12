namespace Library.WinForms

open System
open System.Drawing
open System.Windows.Forms
open Library.Core.Models
open Library.Core.Services
open Library.WinForms.UI
open Library.WinForms.Forms

type MainForm() as this =
    inherit Form()

    let mutable state : LibraryState = LibraryState.empty

    let grid = BookGrid.create ()
    let searchBox = UIHelpers.createTextBox 240
    let filterBox = new ComboBox(Width = 150, Font = UIHelpers.baseFont, DropDownStyle = ComboBoxStyle.DropDownList)

    let totalValue = UIHelpers.createLabel "0" UIHelpers.titleFont UIHelpers.primaryColor
    let availableValue = UIHelpers.createLabel "0" UIHelpers.titleFont UIHelpers.successColor
    let borrowedValue = UIHelpers.createLabel "0" UIHelpers.titleFont UIHelpers.dangerColor

    /// Re-draws the grid and the counters from the current state.
    let refresh () =
        let baseList =
            match filterBox.SelectedItem with
            | :? string as choice when choice = "Available" -> LibraryService.getAvailableBooks state
            | :? string as choice when choice = "Borrowed" -> LibraryService.getBorrowedBooks state
            | _ -> LibraryService.getAllBooks state

        let query = searchBox.Text.Trim()

        let visible =
            if query = "" then
                baseList
            else
                let matches = LibraryService.searchByTitle query state |> List.map (fun book -> book.Id) |> Set.ofList
                baseList |> List.filter (fun book -> Set.contains book.Id matches)

        BookGrid.showBooks grid visible
        totalValue.Text <- string (LibraryService.countAll state)
        availableValue.Text <- string (LibraryService.countAvailable state)
        borrowedValue.Text <- string (LibraryService.countBorrowed state)

    /// Runs an operation on the selected book and updates the state on success.
    let applyToSelected (operation: int -> LibraryState -> Result<LibraryState * Library.Core.Domain.Book, LibraryError>) (successText: string) =
        match BookGrid.tryGetSelectedId grid with
        | None -> UIHelpers.showError "Please select a book first."
        | Some id ->
            match operation id state with
            | Ok(newState, book) ->
                state <- newState
                refresh ()
                UIHelpers.showInfo (sprintf "%s: %s" successText book.Title)
            | Error error -> UIHelpers.showError (LibraryService.describeError error)

    let createCard (caption: string) (value: Label) (left: int) =
        let card = new Panel(Width = 180, Height = 80, BackColor = UIHelpers.cardColor, Left = left, Top = 70)
        let captionLabel = UIHelpers.createLabel caption UIHelpers.baseFont UIHelpers.mutedTextColor
        captionLabel.Location <- Point(14, 8)
        value.Location <- Point(14, 30)
        card.Controls.Add captionLabel
        card.Controls.Add value
        card

    do
        this.Text <- "Library Management System"
        this.ClientSize <- Size(980, 640)
        this.MinimumSize <- Size(900, 560)
        this.StartPosition <- FormStartPosition.CenterScreen
        this.BackColor <- UIHelpers.backgroundColor
        this.Font <- UIHelpers.baseFont

        // Title
        let title = UIHelpers.createLabel "Library Management System" UIHelpers.headingFont UIHelpers.textColor
        title.Location <- Point(20, 20)
        let subtitle = UIHelpers.createLabel "Add, search, borrow and return books" UIHelpers.baseFont UIHelpers.mutedTextColor
        subtitle.Location <- Point(20, 44)
        this.Controls.Add title
        this.Controls.Add subtitle

        // Dashboard cards
        this.Controls.Add(createCard "Total books" totalValue 20)
        this.Controls.Add(createCard "Available" availableValue 215)
        this.Controls.Add(createCard "Borrowed" borrowedValue 410)

        // Toolbar
        let toolbar = new Panel(Left = 20, Top = 165, Width = 940, Height = 44, BackColor = Color.Transparent)
        toolbar.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

        let searchLabel = UIHelpers.createLabel "Search title:" UIHelpers.boldFont UIHelpers.textColor
        searchLabel.Location <- Point(0, 10)
        searchBox.Location <- Point(95, 6)

        filterBox.Items.AddRange [| box "All"; box "Available"; box "Borrowed" |]
        filterBox.SelectedIndex <- 0
        filterBox.Location <- Point(350, 6)

        let addButton = UIHelpers.createButton "Add Book" UIHelpers.primaryColor 110
        addButton.Location <- Point(530, 4)
        let borrowButton = UIHelpers.createButton "Borrow" UIHelpers.warningColor 110
        borrowButton.Location <- Point(650, 4)
        let returnButton = UIHelpers.createButton "Return" UIHelpers.successColor 110
        returnButton.Location <- Point(770, 4)

        toolbar.Controls.AddRange [| searchLabel :> Control; searchBox :> Control; filterBox :> Control; addButton :> Control; borrowButton :> Control; returnButton :> Control |]
        this.Controls.Add toolbar

        // Grid inside a white card
        let gridHost = new Panel(Left = 20, Top = 220, Width = 940, Height = 400, BackColor = UIHelpers.cardColor, Padding = Padding(1))
        gridHost.Anchor <- AnchorStyles.Top ||| AnchorStyles.Bottom ||| AnchorStyles.Left ||| AnchorStyles.Right
        gridHost.Controls.Add grid
        this.Controls.Add gridHost

        // Events: handlers only call LibraryService and refresh.
        searchBox.TextChanged.Add(fun _ -> refresh ())
        filterBox.SelectedIndexChanged.Add(fun _ -> refresh ())
        borrowButton.Click.Add(fun _ -> applyToSelected LibraryService.borrowBook "Borrowed")
        returnButton.Click.Add(fun _ -> applyToSelected LibraryService.returnBook "Returned")

        addButton.Click.Add(fun _ ->
            use dialog = new BookForm(state)

            if dialog.ShowDialog(this) = DialogResult.OK then
                match dialog.ResultState with
                | Some newState ->
                    state <- newState
                    refresh ()
                | None -> ())

        refresh ()
