namespace Library.Core.Models

open Library.Core.Domain

/// The whole library is an immutable Map keyed by the unique book ID.
type LibraryState = Map<int, Book>

module LibraryState =
    let empty : LibraryState = Map.empty
