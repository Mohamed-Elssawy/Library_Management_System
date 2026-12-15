module Library.Tests.LibraryServiceTests

open System
open Xunit
open Library.Core.Domain
open Library.Core.Models
open Library.Core.Services

let private fixedDate = DateTimeOffset(2026, 11, 25, 10, 0, 0, TimeSpan.Zero)

/// Builds a library with three Available books (IDs 1-3).
let private sampleState () : LibraryState =
    let add title author genre state =
        match LibraryService.addBook title author genre state with
        | Ok(next, _) -> next
        | Error error -> failwithf "Setup failed: %A" error

    LibraryState.empty
    |> add "The Great Gatsby" "F. Scott Fitzgerald" "Classic"
    |> add "Great Expectations" "Charles Dickens" "Classic"
    |> add "Dune" "Frank Herbert" "Science Fiction"

let private unwrap result =
    match result with
    | Ok value -> value
    | Error error -> failwithf "Expected Ok but got %A" error

// 1. Adding a valid book
[<Fact>]
let ``Adding a valid book stores it as Available`` () =
    let state, book = LibraryService.addBook "Dune" "Frank Herbert" "Sci-Fi" LibraryState.empty |> unwrap
    Assert.Equal(1, book.Id)
    Assert.Equal(Available, book.Status)
    Assert.Equal(1, Map.count state)
    Assert.True(Map.containsKey 1 state)

// 2. Rejecting an empty title
[<Fact>]
let ``Adding a book with an empty title is rejected`` () =
    match LibraryService.addBook "   " "Author" "Genre" LibraryState.empty with
    | Error(EmptyField "Title") -> ()
    | other -> failwithf "Expected EmptyField Title but got %A" other

// 3. Rejecting duplicate IDs
[<Fact>]
let ``Adding a book with an existing ID is rejected`` () =
    match LibraryService.addBookWithId 1 "Another" "Someone" "Genre" (sampleState ()) with
    | Error(DuplicateId 1) -> ()
    | other -> failwithf "Expected DuplicateId 1 but got %A" other

// 4. Searching by exact title
[<Fact>]
let ``Search finds a book by exact title`` () =
    let found = LibraryService.searchByTitle "Dune" (sampleState ())
    Assert.Equal(1, List.length found)
    Assert.Equal("Dune", (List.head found).Title)

// 5. Searching by partial title (returns all matches)
[<Fact>]
let ``Search by partial title returns every match`` () =
    let found = LibraryService.searchByTitle "Great" (sampleState ())
    Assert.Equal(2, List.length found)

// 6. Searching with different letter casing
[<Fact>]
let ``Search ignores letter casing`` () =
    let found = LibraryService.searchByTitle "gReAt gAtSbY" (sampleState ())
    Assert.Equal(1, List.length found)

[<Fact>]
let ``Search with no match returns an empty list`` () =
    let found = LibraryService.searchByTitle "Nonexistent" (sampleState ())
    Assert.Empty found


// Continuing with more tests for borrowing, returning, and other operations would follow a similar pattern, ensuring that the LibraryService behaves as expected under various scenarios. With Malak Hany 
// 7. Borrowing an available book
[<Fact>]
let ``Borrowing an available book marks it Borrowed with the date`` () =
    let state, book = LibraryService.borrowBookAt fixedDate 1 (sampleState ()) |> unwrap
    Assert.Equal(Borrowed fixedDate, book.Status)
    Assert.Equal(Borrowed fixedDate, (Map.find 1 state).Status)

// 8. Rejecting borrowing an already borrowed book
[<Fact>]
let ``Borrowing an already borrowed book is rejected`` () =
    let state, _ = LibraryService.borrowBookAt fixedDate 1 (sampleState ()) |> unwrap

    match LibraryService.borrowBookAt fixedDate 1 state with
    | Error(AlreadyBorrowed 1) -> ()
    | other -> failwithf "Expected AlreadyBorrowed 1 but got %A" other

// 9. Returning a borrowed book
[<Fact>]
let ``Returning a borrowed book makes it Available`` () =
    let borrowed, _ = LibraryService.borrowBookAt fixedDate 2 (sampleState ()) |> unwrap
    let state, book = LibraryService.returnBook 2 borrowed |> unwrap
    Assert.Equal(Available, book.Status)
    Assert.Equal(Available, (Map.find 2 state).Status)

// 10. Rejecting returning an available book
[<Fact>]
let ``Returning an available book is rejected`` () =
    match LibraryService.returnBook 1 (sampleState ()) with
    | Error(AlreadyAvailable 1) -> ()
    | other -> failwithf "Expected AlreadyAvailable 1 but got %A" other

// 11. Handling a non-existing book ID
[<Fact>]
let ``Borrowing or returning a missing book reports BookNotFound`` () =
    let state = sampleState ()

    match LibraryService.borrowBookAt fixedDate 99 state with
    | Error(BookNotFound 99) -> ()
    | other -> failwithf "Expected BookNotFound 99 but got %A" other

    match LibraryService.returnBook 99 state with
    | Error(BookNotFound 99) -> ()
    | other -> failwithf "Expected BookNotFound 99 but got %A" other

// 12. Filtering available and borrowed books
[<Fact>]
let ``Available and borrowed filters return the correct books`` () =
    let state, _ = LibraryService.borrowBookAt fixedDate 2 (sampleState ()) |> unwrap
    let available = LibraryService.getAvailableBooks state
    let borrowed = LibraryService.getBorrowedBooks state


    Assert.Equal(2, List.length available)
    Assert.Equal(1, List.length borrowed)
    Assert.Equal(2, (List.head borrowed).Id)
    Assert.Equal(3, List.length (LibraryService.getAllBooks state))
