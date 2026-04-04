using System.Linq.Expressions;

namespace Restaurants.Domain.Repositories.GenericRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);
        Task<bool> IsExist(Expression<Func<T, bool>> expression);
        Task<T?> GetWithFilter(Expression<Func<T, bool>> expression);
        Task AddAsync(T entity);
        IQueryable<T> GetWithInclude(
            Expression<Func<T, bool>> expression,
            params Expression<Func<T, object>>[] includes);
        Task SoftDelete(T entity);
        Task UpdateAsync(T entity);

        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
        void SaveIncluded(T entity, params string[] properties);

        IQueryable<T> Get(Expression<Func<T, bool>> expression);

        IQueryable<T> Query();
    }
}
