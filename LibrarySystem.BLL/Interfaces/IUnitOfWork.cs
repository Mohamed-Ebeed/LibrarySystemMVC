namespace LibrarySystem.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        IAuthorRepository Authors { get; }
        Task<int> SaveChangesAsync();
    }
}
