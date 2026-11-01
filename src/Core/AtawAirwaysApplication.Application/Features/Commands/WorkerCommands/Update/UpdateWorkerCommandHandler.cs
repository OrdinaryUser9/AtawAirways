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

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Update;

internal class UpdateWorkerCommandHandler(
    IWorkerReadRepository workerReadRepository,
    IPositionReadRepository positionReadRepository,
    IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateWorkerCommandHandler> logger) : IRequestHandler<UpdateWorkerCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdateWorkerCommandRequest request, CancellationToken cancellationToken)
    {
        Worker? worker = await workerReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (worker is null)
        {
            logger.LogWarning("Worker update failed: Worker with ID {WorkerId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        string normalizedPassport = request.PassportNumber.Trim().ToUpperInvariant();

        bool positionExists = await positionReadRepository.ExistsByIdAsync(request.PositionId, cancellationToken);
        if (!positionExists)
        {
            logger.LogWarning("Worker update failed: Position with ID {PositionId} was not found.", request.PositionId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool airportExists = await airportReadRepository.ExistsByIdAsync(request.AirportId, cancellationToken);
        if (!airportExists)
        {
            logger.LogWarning("Worker update failed: Airport with ID {AirportId} was not found.", request.AirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        if (!await workerReadRepository.IsEmailUniqueAsync(normalizedEmail, request.Id, cancellationToken))
        {
            logger.LogWarning("Worker update failed: Email {Email} is already in use by another worker.", normalizedEmail);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        if (!await workerReadRepository.IsPassportUniqueAsync(normalizedPassport, request.Id, cancellationToken))
        {
            logger.LogWarning("Worker update failed: Passport number {Passport} is already in use by another worker.", normalizedPassport);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        {
            worker.FirstName = request.FirstName.Trim();
            worker.MiddleName = request.MiddleName?.Trim();
            worker.LastName = request.LastName.Trim();
            worker.DateOfBirth = request.DateOfBirth;
            worker.Gender = request.Gender;
            worker.Email = normalizedEmail;
            worker.PhoneNumber = request.PhoneNumber.Trim();
            worker.PassportNumber = normalizedPassport;
            worker.PassportIssuerCountry = request.PassportIssuerCountry.Trim();
            worker.PassportExpirationDate = request.PassportExpirationDate;
            worker.PositionId = request.PositionId;
            worker.AirportId = request.AirportId;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully updated worker {WorkerId}.", worker.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
