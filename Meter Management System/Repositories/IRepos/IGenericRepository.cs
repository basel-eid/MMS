using System.Linq.Expressions;

namespace Meter_Management_System.Repositories.IRepos
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<(IEnumerable<T> items, int totalCount)> GetPagedAsync(
            Expression<Func<T, bool>> filter,
            int pageNumber,
            int pageSize,
            params Expression<Func<T, object>>[] includes);
        Task<T?> GetByIdWithIncludeAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> GetAllWithIncludeAsync(params Expression<Func<T, object>>[] includes);
        Task<(IEnumerable<T> items, int totalCount)> GetAllWithages(
        Expression<Func<T, bool>> filter,
        int pageNumber,
        int pageSize,
        params Expression<Func<T, object>>[] includes);
    }
}
