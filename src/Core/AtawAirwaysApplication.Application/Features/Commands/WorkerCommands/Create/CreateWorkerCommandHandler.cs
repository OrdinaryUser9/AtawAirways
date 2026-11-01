using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Create;

internal class CreateWorkerCommandHandler(
    IWorkerReadRepository workerReadRepository,
    IWorkerWriteRepository workerWriteRepository,
    IPositionReadRepository positionReadRepository,
    IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateWorkerCommandHandler> logger) : IRequestHandler<CreateWorkerCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateWorkerCommandRequest request, CancellationToken cancellationToken)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        string normalizedPassport = request.PassportNumber.Trim().ToUpperInvariant();

        bool positionExists = await positionReadRepository.ExistsByIdAsync(request.PositionId, cancellationToken);
        if (!positionExists)
        {
            logger.LogWarning("Worker creation failed: Position with ID {PositionId} was not found.", request.PositionId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool airportExists = await airportReadRepository.ExistsByIdAsync(request.AirportId, cancellationToken);
        if (!airportExists)
        {
            logger.LogWarning("Worker creation failed: Airport with ID {AirportId} was not found.", request.AirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        if (!await workerReadRepository.IsEmailUniqueAsync(normalizedEmail, null, cancellationToken))
        {
            logger.LogWarning("Worker creation failed: Email {Email} is already registered.", normalizedEmail);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        if (!await workerReadRepository.IsPassportUniqueAsync(normalizedPassport, null, cancellationToken))
        {
            logger.LogWarning("Worker creation failed: Passport number {Passport} is already registered.", normalizedPassport);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        Worker worker = new()
        {
            FirstName = request.FirstName.Trim(),
            MiddleName = request.MiddleName?.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber.Trim(),
            PassportNumber = normalizedPassport,
            PassportIssuerCountry = request.PassportIssuerCountry.Trim(),
            PassportExpirationDate = request.PassportExpirationDate,
            PositionId = request.PositionId,
            AirportId = request.AirportId
        };

        await workerWriteRepository.AddAsync(worker, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully created worker {WorkerId} ({Email}).", worker.Id, worker.Email);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
