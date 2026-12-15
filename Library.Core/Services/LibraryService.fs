namespace Library.Core.Services

open System
open Library.Core.Domain
open Library.Core.Models

/// every error possible
type LibraryError =
    | EmptyField of fieldName: string
    | DuplicateId of int
    | BookNotFound of int
    | AlreadyBorrowed of int
    | AlreadyAvailable of int

module LibraryService =

    /// a readable message for each error
    let describeError (error: LibraryError) : string =
        match error with 
        | EmptyField fieldname -> sprintf "%s is required and cannot be empty." fieldname
        | DuplicateId id -> sprintf "A book with ID %d already exists." id
        | BookNotFound id -> sprintf "No book with ID %d was found." id
        | AlreadyBorrowed id -> sprintf "Book %d is already borrowed." id
        | AlreadyAvailable id -> sprintf "Book %d is already available, so it cannot be returned." id

    let private isBlank (text: string) = String.IsNullOrWhiteSpace text
    
    /// next free ID = highest existing ID + 1
    let generateNextId (state: LibraryState) : int =
        if Map.isEmpty state then
            1
        else
            (state |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

    let private validateFields (title: string) (author: string) (genre: string) : Result<unit, LibraryError> =
        if isBlank title then Error(EmptyField "Title")
        elif isBlank author then Error(EmptyField "Author")
        elif isBlank genre then Error(EmptyField "Genre")
        else Ok()

    /// add a book with explicit ID with validation
    let addBookWithId
        (id: int)
        (title: string)
        (author: string)
        (genre: string)
        (state: LibraryState)
        : Result<LibraryState * Book, LibraryError> =
        match validateFields title author genre with
        | Error error -> Error error
        | Ok() ->
            if Map.containsKey id state then
                Error(DuplicateId id)
            else
                let book =
                    { Id = id
                      Title = title.Trim()
                      Author = author.Trim()
                      Genre = genre.Trim()
                      Status = Available }

                Ok(Map.add id book state, book)

    /// add a book with generating a unique id automaticaly
    let addBook
        (title: string)
        (author: string)
        (genre: string)
        (state: LibraryState)
        : Result<LibraryState * Book, LibraryError> =
        addBookWithId (generateNextId state) title author genre state

    // ---------- B. Search ----------

    /// Case-insensitive partial title search. Returns every match,
    /// or an empty list when nothing matches.
    let searchByTitle (query: string) (state: LibraryState) : Book list =
        let trimmed = (if isNull query then "" else query).Trim()

        state
        |> Map.toList
        |> List.map snd
        |> List.filter (fun book -> book.Title.Contains(trimmed, StringComparison.OrdinalIgnoreCase))

    /// Borrows a book, stamping it with the supplied date.
    /// The date is a parameter so tests are deterministic.
    let borrowBookAt
        (borrowDate: DateTimeOffset)
        (id: int)
        (state: LibraryState)
        : Result<LibraryState * Book, LibraryError> =
        match Map.tryFind id state with
        | None -> Error(BookNotFound id)
        | Some book ->
            match book.Status with
            | Borrowed _ -> Error(AlreadyBorrowed id)
            | Available ->
                let updated = { book with Status = Borrowed borrowDate }
                Ok(Map.add id updated state, updated)

                   /// Borrows a book using the current time (DateTimeOffset.Now).
    let borrowBook (id: int) (state: LibraryState) : Result<LibraryState * Book, LibraryError> =
        borrowBookAt DateTimeOffset.Now id state

        
    let returnBook (id: int) (state: LibraryState) : Result<LibraryState * Book, LibraryError> =
        match Map.tryFind id state with
        | None -> Error(BookNotFound id)
        | Some book ->
            match book.Status with
            | Available -> Error(AlreadyAvailable id)
            | Borrowed _ ->
                let updated = { book with Status = Available }
                Ok(Map.add id updated state, updated)

    let getAllBooks (state: LibraryState) : Book list =
        state |> Map.toList |> List.map snd

    let getAvailableBooks (state: LibraryState) : Book list =
        getAllBooks state
        |> List.filter (fun book ->
            match book.Status with
            | Available -> true
            | Borrowed _ -> false)

    let getBorrowedBooks (state: LibraryState) : Book list =
        getAllBooks state
        |> List.filter (fun book ->
            match book.Status with
            | Borrowed _ -> true
            | Available -> false)
    // ---------- Dashboard counters ----------

    let countAll (state: LibraryState) : int = Map.count state
    let countAvailable (state: LibraryState) : int = getAvailableBooks state |> List.length
    let countBorrowed (state: LibraryState) : int = getBorrowedBooks state |> List.length

