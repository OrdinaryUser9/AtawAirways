using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;

public interface IAirportReadRepository : IReadRepository<Airport>
{
    Airport? GetAirportByName(string name);
    Task<Airport?> GetAirportByNameAsync(string name, CancellationToken cancellationToken = default);
}
