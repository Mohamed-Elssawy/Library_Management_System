namespace Library.Core.Domain

open System

/// A book is either on the shelf or borrowed on a specific date.
/// The date lives inside the Borrowed case, so an inconsistent state
/// (e.g. "available" with a borrow date) cannot be represented.
type BookStatus =
    | Available
    | Borrowed of DateTimeOffset
