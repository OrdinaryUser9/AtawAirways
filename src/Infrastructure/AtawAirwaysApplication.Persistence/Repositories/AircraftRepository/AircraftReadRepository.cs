using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AircraftRepository;

public class AircraftReadRepository(AppDbContext context) :
    ReadRepository<Aircraft>(context),
    IAircraftReadRepository
{
    public Aircraft? GetAircraftByRegistrationNumber(string registrationNumber)
    {
        return Table
            .FirstOrDefault(x => x.RegistrationNumber == registrationNumber);
    }

    public async Task<Aircraft?> GetAircraftByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default)
    {
        return await Table
            .FirstOrDefaultAsync(x => x.RegistrationNumber == registrationNumber, cancellationToken);
    }

    public bool AircraftExistsByRegistrationNumber(string registrationNumber)
    {
        return Table
            .Any(x => x.RegistrationNumber == registrationNumber);
    }

    public async Task<bool> AircraftExistsByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default)
    {
        return await Table
            .AnyAsync(x => x.RegistrationNumber == registrationNumber, cancellationToken);
    }
}
