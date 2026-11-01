using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Update;

internal class UpdateBookingCommandHandler(
    IBookingReadRepository bookingReadRepository,
    IFlightReadRepository flightReadRepository,
    IPassengerReadRepository passengerReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<UpdateBookingCommandHandler> logger) : IRequestHandler<UpdateBookingCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdateBookingCommandRequest request, CancellationToken cancellationToken)
    {
        Booking? booking = await bookingReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (booking is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        bool flightExists = await flightReadRepository.ExistsByIdAsync(request.FlightId, cancellationToken);
        if (!flightExists)
            return new ErrorResult(HttpStatusCode.NotFound);

        Passenger? passenger = await passengerReadRepository.GetByIdAsync(request.PassengerId, cancellationToken);
        if (passenger is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            booking.Seat = request.Seat.Trim().ToUpperInvariant();
            booking.TravelClass = request.TravelClass;
            booking.PassengerId = request.PassengerId;
            booking.FlightId = request.FlightId;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        try
        {
            await emailService.SendEmail(passenger.Email,
                "Your booking has been modified - Ataw Airways",
                "<h1>TEXT</h1>",
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Failed to send booking modification email. BookingId: {BookingId}, PassengerEmail: {Email}",
                booking.Id,
                passenger.Email);
        }

        return new SuccessResult(HttpStatusCode.OK);
    }
}
