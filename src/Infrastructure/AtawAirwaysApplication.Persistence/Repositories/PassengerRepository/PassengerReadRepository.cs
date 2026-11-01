using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.PassengerRepository;

public class PassengerReadRepository(AppDbContext context) :
    ReadRepository<Passenger>(context),
    IPassengerReadRepository
{
    public Passenger? GetPassengerByPassport(string passportNumber)
    {

        return Table.FirstOrDefault(x => x.PassportNumber == passportNumber);
    }

    public async Task<Passenger?> GetPassengerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.PassportNumber == passportNumber, cancellationToken);
    }

    public Passenger? GetPassengerByEmail(string email)
    {
        return Table.FirstOrDefault(x => x.Email == email);    
    }

    public async Task<Passenger?> GetPassengerByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public bool IsEmailUnique(string email, Guid? excludePassengerId = null)
    {
        return !Table
            .Any(p => p.Email == email &&
                    (!excludePassengerId.HasValue || p.Id != excludePassengerId.Value));
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludePassengerId = null, CancellationToken cancellationToken = default)
    {
        return !await Table
            .AnyAsync(p => p.Email == email &&
                           (!excludePassengerId.HasValue || p.Id != excludePassengerId.Value),
                      cancellationToken);
    }

    public bool IsPassportUnique(string passportNumber, Guid? excludePassengerId = null)
    {
        return !Table
            .Any(p => p.PassportNumber == passportNumber &&
                    (!excludePassengerId.HasValue || p.Id != excludePassengerId.Value));
    }

    public async Task<bool> IsPassportUniqueAsync(string passportNumber, Guid? excludePassengerId = null, CancellationToken cancellationToken = default)
    {
        return !await Table
            .AnyAsync(p => p.PassportNumber == passportNumber &&
                           (!excludePassengerId.HasValue || p.Id != excludePassengerId.Value),
                      cancellationToken);
    }
}
