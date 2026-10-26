using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;

public interface IWorkerReadRepository : IReadRepository<Worker>
{
    Worker? GetWorkerByPassport(string passportNumber);
    Task<Worker?> GetWorkerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default);
    Worker? GetWorkerByEmail(string email);
    Task<Worker?> GetWorkerByEmailAsync(string email, CancellationToken cancellationToken = default);
}
