using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;

public interface IAircraftReadRepository : IReadRepository<Aircraft>
{
    Aircraft? GetAircraftByRegistrationNumber(string registrationNumber);
    Task<Aircraft?> GetAircraftByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default);
    bool AircraftExistsByRegistrationNumber(string registrationNumber);
    Task<bool> AircraftExistsByRegistrationNumberAsync(string registrationNumber, CancellationToken cancellationToken = default);
}
