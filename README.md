# Session 1 - MVC Intro + N-Tier Architecture

Library System in ASP.NET Core MVC with 3 layers:
- **LibrarySystem.DAL**: models (BaseEntity, Author, Book, ApplicationUser) + ApplicationDbContext (IdentityDbContext) + migration
- **LibrarySystem.BLL**: business layer (references DAL)
- **LibrarySystem.PL**: MVC project (references BLL), services registered in ApplicationServiceExtension
- Author 1 => * Book

## Run
1. `Update-Database` (Default project: LibrarySystem.DAL, startup: LibrarySystem.PL)
2. Run LibrarySystem.PL
