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

    /

// Continuing with more tests for borrowing, returning, and other operations would follow a similar pattern, ensuring that the LibraryService behaves as expected under various scenarios. With Malak Hany 
