using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;

public interface IPassengerReadRepository : IReadRepository<Passenger>
{
    Passenger? GetPassengerByPassport(string passportNumber);
    Task<Passenger?> GetPassengerByPassportAsync(string passportNumber, CancellationToken cancellationToken = default);
    Passenger? GetPassengerByEmail(string email);
    Task<Passenger?> GetPassengerByEmailAsync(string email, CancellationToken cancellationToken = default);
}
