using Domain.Entities;
using System.Linq.Expressions;

namespace Restaurants.Domain.Repositories.GenericRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<bool> IsExist(Expression<Func<T, bool>> expression);
        Task<T?> GetWithFilter(Expression<Func<T, bool>> expression);
        Task AddAsync(T entity);
        Task UpdateAsync(int id, T entity);
        Task SoftDelete(T entity);
        Task DeleteAsync(T entity);
        Task SaveChanges();
        IQueryable<T> Query();
    }
}
