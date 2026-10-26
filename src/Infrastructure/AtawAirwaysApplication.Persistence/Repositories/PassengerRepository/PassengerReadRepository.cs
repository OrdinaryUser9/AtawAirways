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
}
