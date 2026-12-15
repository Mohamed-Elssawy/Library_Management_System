
namespace Library.Core.Models

open Library.Core.Domain

/// The library is an immutable Map.
/// Each book is stored using its unique ID as the key.
type LibraryState = Map<int, Book>

module LibraryState =

    /// Creates an empty library.
    let empty : LibraryState = Map.empty

    /// Checks whether a book ID already exists.
    let contains (id: int) (state: LibraryState) : bool =
        Map.containsKey id state

    /// Retrieves a book using its ID.
    let tryFind (id: int) (state: LibraryState) : Book option =
        Map.tryFind id state

    /// Adds a book if its ID does not already exist.
    let tryAdd (book: Book) (state: LibraryState) : LibraryState option =
        if contains book.Id state then
            None
        else
            Some (Map.add book.Id book state)

    /// Updates a book only if its ID already exists.
    let tryUpdate (book: Book) (state: LibraryState) : LibraryState option =
        if contains book.Id state then
            Some (Map.add book.Id book state)
        else
            None

    /// Generates the next available book ID.
    let nextId (state: LibraryState) : int =
        if Map.isEmpty state then
            1
        else
            (state |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

