using AtawAirwaysApplication.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories;

public interface IRepository<TEntity>
    where TEntity : class, IEntity
{
    DbSet<TEntity> Table { get; }
}
