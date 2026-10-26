using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AirportRepository;

public class AirportReadRepository(AppDbContext context) :
    ReadRepository<Airport>(context),
    IAirportReadRepository
{
    public Airport? GetAirportByName(string name)
    {
        return Table.FirstOrDefault(x => x.Name == name);
    }

    public async Task<Airport?> GetAirportByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }
}
