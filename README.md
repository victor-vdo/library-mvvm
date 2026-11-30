# Library MVVM

Library management system, rewritten in **ASP.NET Core Razor Pages** following the **MVVM** pattern. This is the web version of the [original Console Application project](https://github.com/victor-vdo/Library), keeping the same entities and business rules.

Portfolio project: the same system is reimplemented using different technologies (ASP.NET Core MVC, Razor Pages/MVVM, Web Forms, Blazor, etc.), each in its own repository, to compare approaches and the evolution of the .NET stack.

## Why is Razor Pages MVVM?

Unlike MVC (Controller + View + Model), Razor Pages organizes each page as a **View + ViewModel** pair:

- The `.cshtml` file is the **View**.
- The `.cshtml.cs` file (`PageModel`) is the **ViewModel**: it exposes bound properties (`[BindProperty]`) that the View consumes directly through data binding (`asp-for`), with no Controller in between.

## About the project

The application manages a library's collection:

- **Books** — register (title, author, ISBN, year), search by title/author/year, and remove (soft delete, keeping history).
- **Users** — register with name and e-mail (unique).
- **Loans** — link between a user and a book, with a 7-day due date and recorded returns.

Some business rules enforced in the service layer:

- A book cannot be loaned if it's already on loan.
- A book cannot be removed while it has an active loan.
- ISBN and e-mail must be unique.
- Each loan automatically shows whether it's **on time**, **late** (with the number of days late), or **returned**.

## Stack

- ASP.NET Core Razor Pages (.NET 8)
- Entity Framework Core + SQLite
- Bootstrap

## Structure

```
Pages/Books/   View + PageModel (ViewModel) for books
Pages/Users/   View + PageModel (ViewModel) for users
Pages/Loans/   View + PageModel (ViewModel) for loans
Services/      Business rules (BookService, UserService, LoanService)
Models/        Entities (Book, User, Loan)
Data/          DbContext (EF Core)
Migrations/    EF Core migrations
```

## How to run

```powershell
dotnet ef database update
dotnet run
```

The SQLite database (`library.db`) is created and migrated automatically on application startup, so the `dotnet ef database update` step is optional.
