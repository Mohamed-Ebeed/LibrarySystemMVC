# Session 2 - Generic Repository + Unit Of Work

Builds on Session 1 and adds in the BLL:
- IGenericRepository<T> / GenericRepository<T> (no SaveChanges inside)
- IAuthorRepository / AuthorRepository
- IUnitOfWork / UnitOfWork with Lazy repositories and one SaveChangesAsync
- UnitOfWork registered as Scoped

## Run
`Update-Database` then run LibrarySystem.PL
