using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeSeat;

internal class ChangeBookingSeatCommandHandler(
    IBookingReadRepository bookingReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<ChangeBookingSeatCommandHandler> logger) : IRequestHandler<ChangeBookingSeatCommandRequest, IResult>
{
    public async Task<IResult> Handle(ChangeBookingSeatCommandRequest request, CancellationToken cancellationToken)
    {
        Booking? booking = await bookingReadRepository
            .GetQueryable(tracking: true)
            .Include(b => b.Passenger)
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (booking is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        if (!await bookingReadRepository
            .IsSeatAvailableAsync(booking.FlightId, request.NewSeat.Trim().ToUpperInvariant(), booking.Id, cancellationToken))
        {
            logger.LogWarning("Seat change failed: Seat {Seat} is not available on flight {FlightId}.",
                request.NewSeat, booking.FlightId);
            return new ErrorResult(HttpStatusCode.BadRequest);
        }

        booking.Seat = request.NewSeat.Trim().ToUpperInvariant();

        await unitOfWork.SaveAsync(cancellationToken);

        if (booking.Passenger is not null)
        {
            try
            {
                await emailService.SendEmail(booking.Passenger.Email,
                    "Your seat change has been confirmed - Ataw Airways",
                    "<h1>TEXT</h1>",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed to send seat change email. BookingId: {BookingId}, PassengerEmail: {Email}",
                    booking.Id,
                    booking.Passenger.Email);
            }
        }

        return new SuccessResult(HttpStatusCode.OK);
    }
}