namespace CIS.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdExampleAsync(int id);

        Task AddAsync(T entity);
        Task SaveChangesAsync();
    }
}
