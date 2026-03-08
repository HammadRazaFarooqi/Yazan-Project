using System.Linq.Expressions;
using Data.Models;

namespace Data.Interfaces;

public interface IBaseRepository<TEntity, TModel> where TEntity : class
{
    // CRUD
    Task<RepositoryResult<TEntity>> AddAsync(TEntity entity);
    Task<RepositoryResult<TModel>> GetAsync(Expression<Func<TEntity, bool>>? where = null, params Expression<Func<TEntity, object>>[] includes);
    Task<RepositoryResult<TEntity>> GetEntityAsync(Expression<Func<TEntity, bool>> where, params Expression<Func<TEntity, object>>[] includes);
    Task<RepositoryResult<bool>> UpdateAsync(TEntity entity);
    Task<RepositoryResult<bool>> DeleteAsync(TEntity entity);

    // GetAll with optional selector
    Task<RepositoryResult<IEnumerable<TModel>>> GetAllAsync(
        bool orderByDecending = false,
        Expression<Func<TEntity, object>>? sortBy = null,
        Expression<Func<TEntity, bool>>? where = null,
        int skip = 0,
        int take = 0,
        params Expression<Func<TEntity, object>>[] includes);

    Task<RepositoryResult<IEnumerable<TSelect>>> GetAllAsync<TSelect>(
        Expression<Func<TEntity, TSelect>> selector,
        bool orderByDecending = false,
        Expression<Func<TEntity, object>>? sortBy = null,
        Expression<Func<TEntity, bool>>? where = null,
        int skip = 0,
        int take = 0,
        params Expression<Func<TEntity, object>>[] includes);

    // Extra functions
    Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null);
    Task<RepositoryResult<TEntity?>> FindEntityAsync(Expression<Func<TEntity, bool>> findBy);
    Task<RepositoryResult<bool>> ExistsAsync(Expression<Func<TEntity, bool>> findBy);
    Task<RepositoryResult<int>> SaveChangesAsync();

    // Transaction management
    Task<RepositoryResult<bool>> BeginTransactionAsync();
    Task<RepositoryResult<bool>> CommitTransactionAsync();
    Task<RepositoryResult<bool>> RollbackTransactionAsync();
}
