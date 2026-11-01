using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;

public interface IWorkerReadRepository : IReadRepository<Worker>
{
    bool IsEmailUnique(string email, Guid? excludeWorkerId = null);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeWorkerId = null, CancellationToken cancellationToken = default);
    bool IsPassportUnique(string passportNumber, Guid? excludeWorkerId = null);
    Task<bool> IsPassportUniqueAsync(string passportNumber, Guid? excludeWorkerId = null, CancellationToken cancellationToken = default);
    Worker? GetWorkerByPassport(string passportNumber);
    Task<Worker?> GetWorkerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default);
    Worker? GetWorkerByEmail(string email);
    Task<Worker?> GetWorkerByEmailAsync(string email, CancellationToken cancellationToken = default);   
}
