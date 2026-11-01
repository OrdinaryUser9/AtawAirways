using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Update;

internal class UpdatePassengerCommandHandler(
    IPassengerReadRepository passengerReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdatePassengerCommandHandler> logger) : IRequestHandler<UpdatePassengerCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdatePassengerCommandRequest request, CancellationToken cancellationToken)
    {
        Passenger? passenger = await passengerReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (passenger is null)
        {
            logger.LogWarning("Passenger update failed: Passenger with ID {PassengerId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        string normalizedPassport = request.PassportNumber.Trim().ToUpperInvariant();

        if (!await passengerReadRepository.IsEmailUniqueAsync(normalizedEmail, request.Id, cancellationToken))
        {
            logger.LogWarning("Passenger update failed: Email {Email} is already used by another passenger.", normalizedEmail);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        if (!await passengerReadRepository.IsPassportUniqueAsync(normalizedPassport, request.Id, cancellationToken))
        {
            logger.LogWarning("Passenger update failed: Passport number {Passport} is already used by another passenger.", normalizedPassport);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        {
            passenger.FirstName = request.FirstName.Trim();
            passenger.MiddleName = request.MiddleName?.Trim();
            passenger.LastName = request.LastName?.Trim();
            passenger.DateOfBirth = request.DateOfBirth;
            passenger.Gender = request.Gender;
            passenger.Email = normalizedEmail;
            passenger.PhoneNumber = request.PhoneNumber.Trim();
            passenger.PassportNumber = normalizedPassport;
            passenger.PassportIssuerCountry = request.PassportIssuerCountry.Trim();
            passenger.PassportExpirationDate = request.PassportExpirationDate;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully updated passenger {PassengerId}.", passenger.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
