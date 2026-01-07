using System.Linq.Expressions;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);

    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task<T> GetByIdAsync(object id);

    Task<IEnumerable<T>> GetAllAsync();  // بدون شرط
    Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate);  // مع شرط

    Task SaveAsync();
}
