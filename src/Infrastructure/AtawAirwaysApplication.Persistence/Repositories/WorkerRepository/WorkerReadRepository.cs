using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.WorkerRepository;

public class WorkerReadRepository(AppDbContext context) :
    ReadRepository<Worker>(context),
    IWorkerReadRepository
{
    public Worker? GetWorkerByPassport(string passportNumber)
    {

        return Table.FirstOrDefault(x => x.PassportNumber == passportNumber);
    }

    public async Task<Worker?> GetWorkerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.PassportNumber == passportNumber, cancellationToken);
    }

    public Worker? GetWorkerByEmail(string email)
    {
        return Table.FirstOrDefault(x => x.Email == email);
    }

    public async Task<Worker?> GetWorkerByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
}
