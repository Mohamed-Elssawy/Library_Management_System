namespace Library.WinForms.UI

open System.Drawing
open System.Windows.Forms
open Library.Core.Domain

/// The DataGridView that lists books, plus helpers to fill it and read the selection.
module BookGrid =

    let create () : DataGridView =
        let grid =
            new DataGridView(
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = UIHelpers.baseFont,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36
            )

        grid.ColumnHeadersDefaultCellStyle.BackColor <- UIHelpers.primaryColor
        grid.ColumnHeadersDefaultCellStyle.ForeColor <- Color.White
        grid.ColumnHeadersDefaultCellStyle.Font <- UIHelpers.boldFont
        grid.AlternatingRowsDefaultCellStyle.BackColor <- Color.FromArgb(249, 250, 251)
        grid.DefaultCellStyle.SelectionBackColor <- Color.FromArgb(191, 219, 254)
        grid.DefaultCellStyle.SelectionForeColor <- UIHelpers.textColor

        let addColumn (header: string) (weight: float32) =
            let column = new DataGridViewTextBoxColumn(HeaderText = header, FillWeight = weight)
            grid.Columns.Add column |> ignore

        addColumn "ID" 8.0f
        addColumn "Title" 30.0f
        addColumn "Author" 22.0f
        addColumn "Genre" 15.0f
        addColumn "Status" 12.0f
        addColumn "Borrow Date" 18.0f
        grid

    /// Replaces the grid rows with the given books.
    let showBooks (grid: DataGridView) (books: Book list) =
        grid.Rows.Clear()

        for book in books do
            let rowIndex =
                grid.Rows.Add(
                    book.Id,
                    book.Title,
                    book.Author,
                    book.Genre,
                    UIHelpers.statusText book.Status,
                    UIHelpers.borrowDateText book.Status
                )

            // Color the status cell using pattern matching on the domain type.
            let statusCell = grid.Rows.[rowIndex].Cells.[4]

            statusCell.Style.ForeColor <-
                match book.Status with
                | Available -> UIHelpers.successColor
                | Borrowed _ -> UIHelpers.dangerColor

            statusCell.Style.Font <- UIHelpers.boldFont

        grid.ClearSelection()

    /// The ID of the selected row, or None when nothing is selected.
    let tryGetSelectedId (grid: DataGridView) : int option =
        if grid.SelectedRows.Count = 0 then
            None
        else
            match grid.SelectedRows.[0].Cells.[0].Value with
            | :? int as id -> Some id
            | _ -> None
