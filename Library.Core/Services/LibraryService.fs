namespace Library.Core.Services

open System
open Library.Core.Domain
open Library.Core.Models

type LibraryError =
    | EmptyField of fieldName: string
    | DuplicateId of int
    | BookNotFound of int
    | AlreadyBorrowed of int
    | AlreadyAvailable of int

module LibraryService =

    let describeError (error: LibraryError) : string =
        match error with 
        | EmptyField fieldname -> sprintf "%s is required and cannot be empty." fieldname
        | DuplicateId id -> sprintf "A book with ID %d already exists." id
        | BookNotFound id -> sprintf "No book with ID %d was found." id
        | AlreadyBorrowed id -> sprintf "Book %d is already borrowed." id
        | AlreadyAvailable id -> sprintf "Book %d is already available, so it cannot be returned." id

    let private isBlank (text: string) = String.IsNullOrWhiteSpace text
    
