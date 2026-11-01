using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeFlight;

internal class ChangeBookingFlightCommandHandler(
    IBookingReadRepository bookingReadRepository,
    IFlightReadRepository flightReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<ChangeBookingFlightCommandHandler> logger) : IRequestHandler<ChangeBookingFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(ChangeBookingFlightCommandRequest request, CancellationToken cancellationToken)
    {
        Booking? booking = await bookingReadRepository
            .GetQueryable(tracking: true)
            .Include(b => b.Passenger)
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (booking is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        Flight? newFlight = await flightReadRepository
            .GetQueryable(tracking: false)
            .Include(f => f.Aircraft)
            .Include(f => f.Bookings)
            .FirstOrDefaultAsync(f => f.Id == request.NewFlightId, cancellationToken);

        if (newFlight is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        int activeBookingsCount = newFlight.Bookings.Count();

        if (activeBookingsCount >= newFlight.Aircraft.PassengerCapacity)
        {
            logger.LogWarning("Flight reschedule failed: Flight {FlightId} is fully booked (Capacity: {Capacity}).",
                newFlight.Id, newFlight.Aircraft.PassengerCapacity);

            return new ErrorResult(HttpStatusCode.BadRequest);
        }

        string? nextAvailableSeat = GetAvailableSeatForClass(newFlight, booking.TravelClass);
        if (nextAvailableSeat is null)
        {
            logger.LogWarning("Flight reschedule failed: No available seats found on flight {FlightId} despite capacity check.", newFlight.Id);
            return new ErrorResult(HttpStatusCode.UnprocessableEntity);
        }

        booking.FlightId = request.NewFlightId;
        booking.Seat = nextAvailableSeat;

        await unitOfWork.SaveAsync(cancellationToken);

        if (booking.Passenger is not null)
        {
            try
            {
                await emailService.SendEmail(booking.Passenger.Email,
                    "Your flight change has been confirmed - Ataw Airways",
                    "<h1>TEXT</h1>",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed to send flight reschedule email. BookingId: {BookingId}, PassengerEmail: {Email}",
                    booking.Id,
                    booking.Passenger.Email);
            }
        }

        return new SuccessResult(HttpStatusCode.OK);
    }

    private static string? GetAvailableSeatForClass(Flight flight, TravelClass travelClass)
    {
        if (flight.Aircraft == null || flight.Aircraft.PassengerCapacity <= 0)
            return null;

        // Collect all currently taken seats on this flight
        HashSet<string> takenSeats = flight.Bookings
            .Where(b => !b.IsDeleted)
            .Select(b => b.Seat)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        char[] letters = ['A', 'B', 'C', 'D', 'E', 'F'];
        int totalRows = (int)Math.Ceiling(flight.Aircraft.PassengerCapacity / (double)letters.Length);

        // Define row ranges per TravelClass based on standard aircraft zoning proportions
        // VIP: Front rows (e.g., 1 to max(1, 5% of rows))
        // Business: Next 15% of rows
        // Premium Economy: Next 20% of rows
        // Economy: Remaining rows to the back

        int vipEndRow = Math.Max(1, (int)(totalRows * 0.05));
        int businessEndRow = Math.Max(vipEndRow + 1, (int)(totalRows * 0.20));
        int premiumEcoEndRow = Math.Max(businessEndRow + 1, (int)(totalRows * 0.40));

        (int startRow, int endRow) range = travelClass switch
        {
            TravelClass.VIP => (1, vipEndRow),
            TravelClass.BusinessClass => (vipEndRow + 1, businessEndRow),
            TravelClass.PremiumEconomy => (businessEndRow + 1, premiumEcoEndRow),
            TravelClass.Economy => (premiumEcoEndRow + 1, totalRows),
            _ => (1, totalRows)
        };

        // Search exclusively within the designated row range for that TravelClass
        for (int row = range.startRow; row <= range.endRow; row++)
        {
            foreach (char letter in letters)
            {
                string seatCode = $"{row}{letter}";
                if (!takenSeats.Contains(seatCode))
                {
                    return seatCode; // Found an available seat in the correct class zone
                }
            }
        }

        return null; // Zone is full
    }
}
