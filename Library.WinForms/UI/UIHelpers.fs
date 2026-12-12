namespace Library.WinForms.UI

open System
open System.Drawing
open System.Windows.Forms
open Library.Core.Domain

/// Shared colors, fonts and small control factories so the look stays consistent.
module UIHelpers =

    let primaryColor = Color.FromArgb(37, 99, 235)
    let successColor = Color.FromArgb(22, 163, 74)
    let dangerColor = Color.FromArgb(220, 38, 38)
    let warningColor = Color.FromArgb(217, 119, 6)
    let backgroundColor = Color.FromArgb(243, 244, 246)
    let cardColor = Color.White
    let textColor = Color.FromArgb(31, 41, 55)
    let mutedTextColor = Color.FromArgb(107, 114, 128)

    let baseFont = new Font("Segoe UI", 10.0f)
    let boldFont = new Font("Segoe UI", 10.0f, FontStyle.Bold)
    let headingFont = new Font("Segoe UI", 12.0f, FontStyle.Bold)
    let titleFont = new Font("Segoe UI", 20.0f, FontStyle.Bold)

    let createLabel (text: string) (font: Font) (color: Color) =
        new Label(Text = text, Font = font, ForeColor = color, AutoSize = true, BackColor = Color.Transparent)

    let createButton (text: string) (color: Color) (width: int) =
        let button =
            new Button(
                Text = text,
                Width = width,
                Height = 34,
                Font = boldFont,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            )

        button.FlatAppearance.BorderSize <- 0
        button

    let createTextBox (width: int) =
        new TextBox(Width = width, Font = baseFont, BorderStyle = BorderStyle.FixedSingle)

    // ----- Text shown for a book status -----

    let statusText (status: BookStatus) : string =
        match status with
        | Available -> "Available"
        | Borrowed _ -> "Borrowed"

    let borrowDateText (status: BookStatus) : string =
        match status with
        | Available -> "-"
        | Borrowed date -> date.ToString("yyyy-MM-dd HH:mm")

    // ----- Message dialogs -----

    let showInfo (message: string) =
        MessageBox.Show(message, "Library Management System", MessageBoxButtons.OK, MessageBoxIcon.Information)
        |> ignore

    let showError (message: string) =
        MessageBox.Show(message, "Library Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        |> ignore
