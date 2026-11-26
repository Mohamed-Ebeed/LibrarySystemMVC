# Session 4 - Edit / Delete, Book Repository + Service, AutoMapper

Builds on Session 3 and adds:
- Authors Edit + Delete (can't delete an author that has books)
- IBookRepository / BookRepository (search by title or ISBN, Include Author)
- IBookService / BookService, Books added to the UnitOfWork
- BookViewModel + AutoMapper BookProfile
- BooksController Index with search + pagination
- AddControllersWithViews moved into the extension method

## Run
`Update-Database` then run LibrarySystem.PL
