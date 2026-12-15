

module LibraryService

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
