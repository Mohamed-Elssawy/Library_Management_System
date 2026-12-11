# Library Management System

A small academic Library Management System written in **F#** on **.NET 10**.
The business logic lives in a UI-independent library, the interface is built with native **Windows Forms** controls, and the logic is covered by **xUnit** tests.

## Features

- Add a new book (title, author, genre). IDs are generated automatically.
- Search books by title (partial match, case-insensitive).
- Borrow a book (the borrow date is recorded).
- Return a borrowed book.
- Show all books, only available books, or only borrowed books.
- Dashboard counters for total, available and borrowed books.

## Project structure

```text
LibraryManagementSystem/
  Library.Core/
    Domain/BookStatus.fs        Available | Borrowed of DateTimeOffset
    Domain/Book.fs              Book record
    Models/LibraryState.fs      Map<int, Book>
    Services/LibraryService.fs  All business logic (Result-based)
  Library.WinForms/
    UI/UIHelpers.fs             Colors, fonts, control factories
    UI/BookGrid.fs              DataGridView setup and helpers
    Forms/BookForm.fs           Add Book dialog
    MainForm.fs                 Main window
    Program.fs                  Entry point
  Library.Tests/
    LibraryServiceTests.fs      xUnit tests (13 tests)
```

## Design decisions

- **Core is independent of the UI.** Library.Core has no reference to Windows Forms.
- **Immutable state.** The library is a `Map<int, Book>`; every operation returns a new state.
- **Result types.** Operations return `Result<LibraryState * Book, LibraryError>`, and the UI replaces its current state with the one returned in `Ok`.
- **Pattern matching on `BookStatus`.** Used for borrowing, returning, filtering and for the status colors in the grid.
- **Deterministic tests.** `borrowBookAt` takes the date as a parameter, so tests do not depend on the clock.
- **No database, no authentication, no external dependencies** beyond xUnit for the tests.

## Requirements

- .NET SDK 10
- Windows to run the Windows Forms application (it can also be built on Linux)

## Build and test

```bash
dotnet build
dotnet test Library.Tests
```

## Run (Windows)

```bash
dotnet run --project Library.WinForms
```

## Screenshots

Add screenshots of the main window and the Add Book dialog here.
