using AtawAirwaysApplication.Application.Abstractions.Repositories;
using AtawAirwaysApplication.Domain.Common.Interfaces;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories;

public class WriteRepository<TEntity>(AppDbContext context) : IWriteRepository<TEntity>
    where TEntity : class, IEntity
{
    public DbSet<TEntity> Table => context.Set<TEntity>();

    public bool Add(TEntity entity)
    {
        EntityEntry<TEntity> entityEntry = Table.Add(entity);
        return entityEntry.State == EntityState.Added;
    }

    public async Task<bool> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        EntityEntry<TEntity> entityEntry = await Table.AddAsync(entity, cancellationToken);
        return entityEntry.State == EntityState.Added;
    }

    public void AddRange(List<TEntity> entities)
    {
        Table.AddRange(entities);
    }

    public async Task AddRangeAsync(List<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await Table.AddRangeAsync(entities, cancellationToken);
    }

    public bool Remove(TEntity entity)
    {
        EntityEntry<TEntity> entityEntry = Table.Remove(entity);
        return entityEntry.State == EntityState.Deleted;
    }

    public void RemoveRange(List<TEntity> entities)
    {
        Table.RemoveRange(entities);
    }

    public bool Update(TEntity entity)
    {
        EntityEntry<TEntity> entityEntry = Table.Update(entity);
        return entityEntry.State == EntityState.Modified;
    }

    public void UpdateRange(List<TEntity> entities)
    {
        Table.UpdateRange(entities);
    }
}
