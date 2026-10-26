using AtawAirwaysApplication.Application.Abstractions.Repositories;
using AtawAirwaysApplication.Domain.Common.Interfaces;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories;

public class ReadRepository<TEntity>(AppDbContext context) : IReadRepository<TEntity>
    where TEntity : class, IEntity
{
    public DbSet<TEntity> Table => context.Set<TEntity>();

    public TEntity? Get(Expression<Func<TEntity, bool>> expression, bool tracking = true)
    {
        IQueryable<TEntity> query = Table;

        if (!tracking)
            query = query.AsNoTracking();

        query = query.Where(expression);

        return query.FirstOrDefault();
    }

    public List<TEntity> GetAll(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true)
    {
        IQueryable<TEntity> query = Table;

        if (!tracking)
            query = query.AsNoTracking();

        if (expression != null)
            query = query.Where(expression);

        return query.ToList();
    }
    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> expression, bool tracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = Table;

        if (!tracking)
            query = query.AsNoTracking();

        query = query.Where(expression);

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = Table;

        if (!tracking)
            query = query.AsNoTracking();

        if (expression != null)
            query = query.Where(expression);

        return await query.ToListAsync(cancellationToken);
    }


    public TEntity? GetById(Guid id)
    {
        return Table.Find(id);
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Table.FindAsync(id, cancellationToken);
    }

    public IQueryable<TEntity> GetQueryable(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true)
    {
        IQueryable<TEntity> query = Table;

        if (!tracking)
            query = query.AsNoTracking();

        if (expression != null)
            query = query.Where(expression);

        return query;
    }

    public bool ExistsById(Guid id)
    {
        return Table.
            Any(x => x.Id == id);
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Table.
            AnyAsync(x => x.Id == id, cancellationToken);
    }
}
