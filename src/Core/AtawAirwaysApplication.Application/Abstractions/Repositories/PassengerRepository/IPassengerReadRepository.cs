using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;

public interface IPassengerReadRepository : IReadRepository<Passenger>
{
    bool IsEmailUnique(string email, Guid? excludePassengerId = null);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludePassengerId = null, CancellationToken cancellationToken = default);
    bool IsPassportUnique(string passportNumber, Guid? excludePassengerId = null);
    Task<bool> IsPassportUniqueAsync(string passportNumber, Guid? excludePassengerId = null, CancellationToken cancellationToken = default);
    Passenger? GetPassengerByPassport(string passportNumber);
    Task<Passenger?> GetPassengerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default);
    Passenger? GetPassengerByEmail(string email);
    Task<Passenger?> GetPassengerByEmailAsync(string email, CancellationToken cancellationToken = default);
}
