module LibraryService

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

