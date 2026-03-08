using System.Diagnostics;
using System.Linq.Expressions;
using Data.Contexts;
using Data.Interfaces;
using Data.Models;
using Domain.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Data.Repositories;

public abstract class BaseRepository<TEntity, TModel> : IBaseRepository<TEntity, TModel>
    where TEntity : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<TEntity> _table;
    private IDbContextTransaction? _transaction;

    protected AppDbContext Context => _context;
    protected DbSet<TEntity> Table => _table;

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<TEntity>();
    }

    #region Transaction Management

        public virtual async Task<RepositoryResult<bool>> BeginTransactionAsync()
        {
            try
            {
                if (_transaction != null)
                    return new RepositoryResult<bool>
                    {
                        Succeeded = false,
                        StatusCode = 409,
                        Error = "Transaction already active"
                    };

                _transaction = await _context.Database.BeginTransactionAsync();

                return new RepositoryResult<bool>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = true
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult<bool>> CommitTransactionAsync()
        {
            if (_transaction == null)
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Error = "No active transaction"
                };

            try
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;

                return new RepositoryResult<bool>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = true
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }

        public virtual async Task<RepositoryResult<bool>> RollbackTransactionAsync()
        {
            if (_transaction == null)
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Error = "No active transaction"
                };

            try
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;

                return new RepositoryResult<bool>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = true
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }

    #endregion

    #region CRUD

        #region Create
            public virtual async Task<RepositoryResult<TEntity>> AddAsync(TEntity? entity)
            {
                if (entity == null)
                    return new RepositoryResult<TEntity>
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Error = "Entity cannot be null"
                    };

                try
                {
                    await _table.AddAsync(entity);
                    await _context.SaveChangesAsync();

                    return new RepositoryResult<TEntity>
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Result = entity
                    };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return new RepositoryResult<TEntity>
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }
        #endregion
        
        #region Read
            public virtual async Task<RepositoryResult<TModel>> GetAsync(
                Expression<Func<TEntity, bool>>? where = null,
                params Expression<Func<TEntity, object>>[] includes)
            {
                IQueryable<TEntity> query = _table;
                foreach (var include in includes)
                    query = query.Include(include);

                var entity = await query.FirstOrDefaultAsync(where ?? (_ => true));
                if (entity == null)
                    return new RepositoryResult<TModel>
                    {
                        Succeeded = false,
                        StatusCode = 404,
                        Error = "Entity not found."
                    };

                return new RepositoryResult<TModel>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = entity.MapTo<TModel>()
                };
            }
            
            public virtual async Task<RepositoryResult<TEntity>> GetEntityAsync(
                Expression<Func<TEntity, bool>> where,
                params Expression<Func<TEntity, object>>[] includes)
            {
                IQueryable<TEntity> query = _table;
                foreach (var include in includes)
                    query = query.Include(include);

                var entity = await query.FirstOrDefaultAsync(where);
                if (entity == null)
                    return new RepositoryResult<TEntity>
                    {
                        Succeeded = false,
                        StatusCode = 404,
                        Error = "Entity not found."
                    };

                return new RepositoryResult<TEntity>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = entity
                };
            }
            
                #region GetAll

                    public virtual async Task<RepositoryResult<IEnumerable<TModel>>> GetAllAsync(
                        bool orderByDecending = false,
                        Expression<Func<TEntity, object>>? sortBy = null,
                        Expression<Func<TEntity, bool>>? where = null,
                        int skip = 0,
                        int take = 0,
                        params Expression<Func<TEntity, object>>[] includes)
                    {
                        IQueryable<TEntity> query = _table;
                        if (where != null) query = query.Where(where);
                        foreach (var include in includes) query = query.Include(include);
                        if (sortBy != null) query = orderByDecending ? query.OrderByDescending(sortBy) : query.OrderBy(sortBy);
                        if (skip > 0) query = query.Skip(skip);
                        if (take > 0) query = query.Take(take);

                        var entities = await query.ToListAsync();
                        var result = entities.Select(e => e.MapTo<TModel>());

                        return new RepositoryResult<IEnumerable<TModel>>
                        {
                            Succeeded = true,
                            StatusCode = 200,
                            Result = result
                        };
                    }

                    public virtual async Task<RepositoryResult<IEnumerable<TSelect>>> GetAllAsync<TSelect>(
                        Expression<Func<TEntity, TSelect>> selector,
                        bool orderByDecending = false,
                        Expression<Func<TEntity, object>>? sortBy = null,
                        Expression<Func<TEntity, bool>>? where = null,
                        int skip = 0,
                        int take = 0,
                        params Expression<Func<TEntity, object>>[] includes)
                    {
                        IQueryable<TEntity> query = _table;
                        if (where != null) query = query.Where(where);
                        foreach (var include in includes) query = query.Include(include);
                        if (sortBy != null) query = orderByDecending ? query.OrderByDescending(sortBy) : query.OrderBy(sortBy);
                        if (skip > 0) query = query.Skip(skip);
                        if (take > 0) query = query.Take(take);

                        var entities = await query.Select(selector).ToListAsync();
                        var result = entities
                            .Where(e => e != null)          // skip nulls
                            .Select(e => e!.MapTo<TSelect>()); // e! to tell compiler it's not null here

                        return new RepositoryResult<IEnumerable<TSelect>>
                        {
                            Succeeded = true,
                            StatusCode = 200,
                            Result = result
                        };
                    }
            
            #endregion
        #endregion
        
        #region Update
            public virtual async Task<RepositoryResult<bool>> UpdateAsync(TEntity? entity)
            {
                if (entity == null)
                    return new RepositoryResult<bool>
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Error = "Entity cannot be null"
                    };

                try
                {
                    _table.Attach(entity);
                    _context.Entry(entity).State = EntityState.Modified;

                    // Save changes asynchronously
                    await _context.SaveChangesAsync();
                    
                    return new RepositoryResult<bool>
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = true
                    };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return new RepositoryResult<bool>
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }
        #endregion
        
        #region Delete
            public virtual async Task<RepositoryResult<bool>> DeleteAsync(TEntity? entity)
            {
                if (entity == null)
                    return new RepositoryResult<bool>
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Error = "Entity cannot be null"
                    };

                try
                {
                    _table.Remove(entity);
                    await _context.SaveChangesAsync();

                    return new RepositoryResult<bool>
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = true
                    };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return new RepositoryResult<bool>
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }
        #endregion
    #endregion

    #region Extras

        public virtual async Task<RepositoryResult<IEnumerable<TEntity>>> FindAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            var result = await _table.Where(predicate).ToListAsync();
            return new RepositoryResult<IEnumerable<TEntity>>
            {
                Succeeded = true,
                StatusCode = 200,
                Result = result
            };
        }
        
        public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null)
        {
            return where != null ? await _table.CountAsync(where) : await _table.CountAsync();
        }

        public virtual async Task<RepositoryResult<TEntity?>> FindEntityAsync(
            Expression<Func<TEntity, bool>> findBy)
        {
            var entity = await _table.FirstOrDefaultAsync(findBy);
            return entity == null
                ? new RepositoryResult<TEntity?> { Succeeded = false, StatusCode = 404, Error = "Entity not found." }
                : new RepositoryResult<TEntity?> { Succeeded = true, StatusCode = 200, Result = entity };
        }

        public virtual async Task<RepositoryResult<bool>> ExistsAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            var exists = await _table.AnyAsync(predicate);
            return new RepositoryResult<bool>
            {
                Succeeded = true,
                StatusCode = 200,
                Result = exists
            };
        }

        public virtual async Task<RepositoryResult<int>> SaveChangesAsync()
        {
            try
            {
                var changes = await _context.SaveChangesAsync();
                return new RepositoryResult<int>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = changes
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new RepositoryResult<int>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }

    #endregion
}

