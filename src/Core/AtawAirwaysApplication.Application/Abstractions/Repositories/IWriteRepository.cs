using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories;

public interface IWriteRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IEntity
{
    bool Add(TEntity entity);
    Task<bool> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void AddRange(List<TEntity> entities);
    Task AddRangeAsync(List<TEntity> entities, CancellationToken cancellationToken = default);
    bool Update(TEntity entity);
    void UpdateRange(List<TEntity> entities);
    bool Remove(TEntity entity);
    void RemoveRange(List<TEntity> entities);
}
