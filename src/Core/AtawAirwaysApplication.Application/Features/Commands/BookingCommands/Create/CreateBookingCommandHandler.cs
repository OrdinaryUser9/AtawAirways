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

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Create;

internal class CreateBookingCommandHandler(
    IBookingWriteRepository bookingWriteRepository,
    IFlightReadRepository flightReadRepository,       
    IPassengerReadRepository passengerReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<CreateBookingCommandHandler> logger) : IRequestHandler<CreateBookingCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateBookingCommandRequest request, CancellationToken cancellationToken)
    {
        bool flightExists = await flightReadRepository.ExistsByIdAsync(request.FlightId, cancellationToken);
        if (!flightExists)
            return new ErrorResult(HttpStatusCode.NotFound);

        Passenger? passenger = await passengerReadRepository.GetByIdAsync(request.PassengerId, cancellationToken);
        if (passenger is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        Booking booking = new()
        {
            Seat = request.Seat.Trim().ToUpperInvariant(),
            TravelClass = request.TravelClass,
            PassengerId = request.PassengerId,
            FlightId = request.FlightId
        };

        await bookingWriteRepository.AddAsync(booking, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        try
        {
            await emailService.SendEmail(passenger.Email,
                "Your booking has been registered - Ataw Airways",
                "<h1>TEXT</h1>",
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Failed to send booking confirmation email. BookingId: {BookingId}, PassengerEmail: {Email}",
                booking.Id,
                passenger.Email);
        }

        return new SuccessResult(HttpStatusCode.Created);
    }
}
