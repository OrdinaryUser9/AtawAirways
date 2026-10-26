using AtawAirwaysApplication.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories;

public interface IReadRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IEntity
{
    List<TEntity> GetAll(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true);
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true, CancellationToken cancellationToken = default);
    TEntity? Get(Expression<Func<TEntity, bool>> expression, bool tracking = true);
    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> expression, bool tracking = true, CancellationToken cancellationToken = default);
    TEntity? GetById(Guid id);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    IQueryable<TEntity> GetQueryable(Expression<Func<TEntity, bool>>? expression = null, bool tracking = true);
    bool ExistsById(Guid id);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
