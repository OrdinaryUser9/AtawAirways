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

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Create;

internal class CreatePassengerCommandHandler(
    IPassengerReadRepository passengerReadRepository,
    IPassengerWriteRepository passengerWriteRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreatePassengerCommandHandler> logger) : IRequestHandler<CreatePassengerCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreatePassengerCommandRequest request, CancellationToken cancellationToken)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        string normalizedPassport = request.PassportNumber.Trim().ToUpperInvariant();

        if (!await passengerReadRepository.IsEmailUniqueAsync(normalizedEmail, null, cancellationToken))
        {
            logger.LogWarning("Passenger creation failed: Email {Email} is already registered.", normalizedEmail);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        if (!await passengerReadRepository.IsPassportUniqueAsync(normalizedPassport, null, cancellationToken))
        {
            logger.LogWarning("Passenger creation failed: Passport number {Passport} is already registered.", normalizedPassport);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        Passenger passenger = new()
        {
            FirstName = request.FirstName.Trim(),
            MiddleName = request.MiddleName?.Trim(),
            LastName = request.LastName?.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber.Trim(),
            PassportNumber = normalizedPassport,
            PassportIssuerCountry = request.PassportIssuerCountry.Trim(),
            PassportExpirationDate = request.PassportExpirationDate,
            AppUserId = request.AppUserId
        };

        await passengerWriteRepository.AddAsync(passenger, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully created passenger {PassengerId} ({Email}).", passenger.Id, passenger.Email);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
