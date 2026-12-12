namespace Library.Core.Services

open System
open Library.Core.Domain
open Library.Core.Models

module LibraryService =

    // ---------- B. Search ----------

    /// Case-insensitive partial title search. Returns every match,
    /// or an empty list when nothing matches.
    let searchByTitle (query: string) (state: LibraryState) : Book list =
        let trimmed = (if isNull query then "" else query).Trim()

        state
        |> Map.toList
        |> List.map snd
        |> List.filter (fun book -> book.Title.Contains(trimmed, StringComparison.OrdinalIgnoreCase))
