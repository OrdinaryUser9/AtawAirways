using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;

public interface IBookingReadRepository : IReadRepository<Booking>
{
    Task<bool> IsSeatAvailableAsync(Guid flightId, string seat, Guid bookingId, CancellationToken cancellationToken = default);
}
