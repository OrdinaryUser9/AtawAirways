using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;

public interface IUnitOfWork
{
    int Save();
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
    IDbContextTransaction BeginTransaction();
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    void CommitTransaction(IDbContextTransaction transaction);
    Task CommitTransactionAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default);
    void RollbackTransaction(IDbContextTransaction transaction);
    Task RollbackTransactionAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default);
}
