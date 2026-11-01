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

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.CheckIn;

internal class CheckInBookingCommandHandler(
    IBookingReadRepository bookingReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<CheckInBookingCommandHandler> logger) : IRequestHandler<CheckInBookingCommandRequest, IResult>
{
    public async Task<IResult> Handle(CheckInBookingCommandRequest request, CancellationToken cancellationToken)
    {
        Booking? booking = await bookingReadRepository
            .GetQueryable(tracking: true)
            .Include(b => b.Passenger)
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (booking is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        if(booking.IsCheckedIn)
            return new ErrorResult(HttpStatusCode.BadRequest, "You are already checked in.");

        {
            booking.IsCheckedIn = true;
            booking.CheckedInAt = DateTime.UtcNow;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        if (booking.Passenger is not null)
        {
            try
            {
                await emailService.SendEmail(booking.Passenger.Email,
                    "Your have successfully checked-in - Ataw Airways",
                    "<h1>TEXT</h1>",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed to send check-in email. BookingId: {BookingId}, PassengerEmail: {Email}",
                    booking.Id,
                    booking.Passenger.Email);
            }
        }

        return new SuccessResult(HttpStatusCode.OK);
    }
}