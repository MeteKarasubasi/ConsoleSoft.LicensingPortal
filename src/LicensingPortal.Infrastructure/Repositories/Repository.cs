using System.Linq.Expressions;
using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Infrastructure.Repositories;

public sealed class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _dbSet.FindAsync(new object[] { id }, cancellationToken).AsTask();

    public Task<T?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        => _dbSet.FindAsync(new object[] { id }, cancellationToken).AsTask();

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);

    public Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => _dbSet.AsNoTracking().SingleOrDefaultAsync(predicate, cancellationToken);

    public async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate, IEnumerable<string> includePaths, CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = _dbSet;
        foreach (var path in includePaths)
            query = query.Include(path);
        return await query.SingleOrDefaultAsync(predicate, cancellationToken);
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => _dbSet.AnyAsync(predicate, cancellationToken);

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => _dbSet.CountAsync(predicate, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await _dbSet.AddAsync(entity, cancellationToken);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);
}
