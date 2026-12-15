namespace Library.WinForms.Forms

open System
open System.Drawing
open System.Windows.Forms
open Library.Core.Models
open Library.Core.Services
open Library.WinForms.UI

/// Dialog for adding a new book. Validation lives in Library.Core.
type BookForm(currentState: LibraryState) as this =
    inherit Form()

    let titleBox = UIHelpers.createTextBox 300
    let authorBox = UIHelpers.createTextBox 300
    let genreBox = UIHelpers.createTextBox 300
    let errorLabel = UIHelpers.createLabel "" UIHelpers.baseFont UIHelpers.dangerColor

    let mutable resultState : LibraryState option = None

    do
        this.Text <- "Add New Book"
        this.ClientSize <- Size(360, 320)
        this.StartPosition <- FormStartPosition.CenterParent
        this.FormBorderStyle <- FormBorderStyle.FixedDialog
        this.MaximizeBox <- false
        this.MinimizeBox <- false
        this.BackColor <- UIHelpers.backgroundColor
        this.Font <- UIHelpers.baseFont

        let addField (caption: string) (box: TextBox) (top: int) =
            let label = UIHelpers.createLabel caption UIHelpers.boldFont UIHelpers.textColor
            label.Location <- Point(30, top)
            box.Location <- Point(30, top + 24)
            this.Controls.Add label
            this.Controls.Add box

        addField "Title" titleBox 20
        addField "Author" authorBox 85
        addField "Genre" genreBox 150

        errorLabel.Location <- Point(30, 222)
        errorLabel.MaximumSize <- Size(300, 0)
        this.Controls.Add errorLabel

        let saveButton = UIHelpers.createButton "Save" UIHelpers.primaryColor 140
        saveButton.Location <- Point(30, 265)
        let cancelButton = UIHelpers.createButton "Cancel" UIHelpers.mutedTextColor 140
        cancelButton.Location <- Point(190, 265)
        this.Controls.Add saveButton
        this.Controls.Add cancelButton

        this.AcceptButton <- saveButton
        this.CancelButton <- cancelButton

        saveButton.Click.Add(fun _ ->
            match LibraryService.addBook titleBox.Text authorBox.Text genreBox.Text currentState with
            | Ok(newState, _) ->
                resultState <- Some newState
                this.DialogResult <- DialogResult.OK
                this.Close()
            | Error error -> errorLabel.Text <- LibraryService.describeError error)

        cancelButton.Click.Add(fun _ ->
            this.DialogResult <- DialogResult.Cancel
            this.Close())

    /// The new library state when the user saved a book, otherwise None.
    member _.ResultState = resultState
