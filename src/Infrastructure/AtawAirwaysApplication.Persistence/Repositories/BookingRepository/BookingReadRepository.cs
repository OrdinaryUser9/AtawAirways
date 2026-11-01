using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.BookingRepository;

public class BookingReadRepository(AppDbContext context) :
    ReadRepository<Booking>(context),
    IBookingReadRepository
{
    public async Task<bool> IsSeatAvailableAsync(Guid flightId, string seat, Guid bookingId, CancellationToken cancellationToken = default)
    {
        return !await context.Bookings
            .AnyAsync(b =>
                b.FlightId == flightId &&
                b.Seat == seat &&
                b.Id != bookingId,
                cancellationToken);
    }
}
